using AgroManager.Services.Results;
using AgroManager.DTOs;
using Microsoft.AspNetCore.Mvc;
using AgroManager.Models;
using AgroManager.Data;
using Microsoft.EntityFrameworkCore;
using AgroManager.Enums;
using AgroManager.Helpers;
using Microsoft.AspNetCore.Authorization;
using AgroManager.DTOs.Despachos;
using AgroManager.Services;
using System.Security.Claims;

namespace AgroManager.Controllers;
[ApiController]
[Route("api/[controller]")]
[Authorize]
public class PedidosController(
    AppDbContext db,
    PedidoDespachoService despachoService,
    PedidoReservaService reservaService) : ControllerBase
{
    [HttpGet]
    public async Task<IActionResult> ListPedidos()
    {
        var pedidos = await db.Pedidos
            .Include(p => p.Cliente)
            .Include(p => p.PedidoDetalles)
                .ThenInclude(pd => pd.Product)
            .Include(p => p.PedidoDetalles)
                .ThenInclude(pd => pd.MovimientoInventarios)
            .AsNoTracking()
            .ToListAsync();

        var response = pedidos
            .Select(p => new PedidoResponse(p))
            .ToList();

        return Ok(response);
    }

    [HttpGet("{id}")]
    public async Task<IActionResult> GetPedido(int id)
    {
        var pedido = await db.Pedidos
            .Include(p => p.Cliente)
            .Include(p => p.PedidoDetalles)
                .ThenInclude(pd => pd.Product)
            .Include(p => p.PedidoDetalles)
                .ThenInclude(pd => pd.MovimientoInventarios)
            .AsNoTracking()
            .FirstOrDefaultAsync(p => p.Id == id);

        if (pedido == null)
        {
            return NotFound();
        }

        var response = new PedidoResponse(pedido);

        return Ok(response);
    }

    [HttpPost]

    public async Task<IActionResult> CreatePedido([FromBody] PedidoRequest request)
    {
        

        var cliente = await db.Clientes
            .FirstOrDefaultAsync(c => c.Id == request.ClienteId);

        if (cliente is null)
        {
            return ApiResponse.BadRequest("El cliente no existe");
        }

        if (!cliente.Activo)
        {
            return ApiResponse.Conflict("No se pueden crear pedidos para clientes desactivados.");
        }
        
        var productIds = request.Detalles
            .Select(d => d.ProductoId)
            .Distinct()
            .ToList();

        var productos = await db.Products
            .Where(p => productIds.Contains(p.Id))
            .ToListAsync();

        if (productIds.Count != productos.Count)
        {
            return ApiResponse.BadRequest("Uno o más productos no existen");
        }
        if (productIds.Count != request.Detalles.Count)
        {
            return ApiResponse.BadRequest("No se permiten productos repetidos en el pedido.");
        }
        if (productos.Any(p => !p.IsActive))
        {
            return ApiResponse.Conflict("No se pueden agregar productos desactivados a un pedido.");
        }

        var productosPorId = productos.ToDictionary(p => p.Id);

        var pedido = new Pedido
        {
            ClienteId = request.ClienteId,
            Fecha = request.Fecha,
            Estado = EstadoPedido.Pendiente,
            MetodoPago = request.MetodoPago,
            PedidoDetalles = request.Detalles.Select(d => new PedidoDetalle
            {
                ProductId = d.ProductoId,
                Cantidad = d.Cantidad,
                PrecioUnitario = productosPorId[d.ProductoId].Price
            }).ToList()
        };

        db.Pedidos.Add(pedido);
        await db.SaveChangesAsync();

        var pedidoCreado = await db.Pedidos
            .Include(p => p.Cliente)
            .Include(p => p.PedidoDetalles)
                .ThenInclude(pd => pd.Product)
            .FirstAsync(p => p.Id == pedido.Id);

        return ApiResponse.Created(new PedidoResponse(pedidoCreado), "Pedido creado", $"/api/pedidos/{pedido.Id}");
    }

    [HttpPatch("{id:int}/confirmar")]
    public async Task<IActionResult> ConfirmarPedido(int id)
    {
        // 1. Obtener el usuario autenticado.
        string? userIdClaim = User.FindFirstValue(
            ClaimTypes.NameIdentifier
        );

        if (!int.TryParse(userIdClaim, out int userId))
        {
            return ApiResponse.Unauthorized(
                "No se pudo identificar al usuario autenticado."
            );
        }

        // 2. Ejecutar la confirmación y reserva.
        ReservarPedidoResult result =
            await reservaService.ReservarPedidoAsync(id, userId);

        // 3. Manejar posibles errores.
        if (!result.Success)
        {
            return result.ErrorType switch
            {
                ServiceErrorType.NotFound =>
                    ApiResponse.NotFound(result.ErrorMessage!),

                ServiceErrorType.Conflict =>
                    ApiResponse.Conflict(result.ErrorMessage!),

                ServiceErrorType.Validation =>
                    ApiResponse.BadRequest(result.ErrorMessage!),

                _ => ApiResponse.ServerError()
            };
        }

        // 4. Devolver el resultado de la reserva.
        return ApiResponse.Ok(
            new
            {
                result.CantidadReservada,
                result.CantidadPendiente
            },
            "Pedido confirmado y stock reservado correctamente."
        );
    }

    [HttpPatch("{id:int}/iniciar-proceso")]
    public async Task<IActionResult> IniciarProcesoPedido(int id)
    {
        var pedido = await db.Pedidos.FindAsync(id);

        if (pedido is null)
        {
            return ApiResponse.NotFound("El pedido no existe.");
        }

        if (pedido.Estado != EstadoPedido.Confirmado)
        {
            return ApiResponse.Conflict(
                "Solamente se pueden iniciar pedidos confirmados."
            );
        }

        pedido.Estado = EstadoPedido.EnProceso;
        pedido.Version++;

        try
        {
            await db.SaveChangesAsync();
        }
        catch (DbUpdateConcurrencyException)
        {
            return ApiResponse.Conflict(
                "El pedido fue modificado por otro usuario. Volvé a consultar su estado antes de intentar nuevamente."
            );
        }

        return ApiResponse.Ok(
            new { },
            "Pedido enviado a proceso correctamente."
        );
    }

    [HttpPatch("{id:int}/cancelar")]
    public async Task<IActionResult> CancelarPedido(int id)
    {
        // 1. Obtener el usuario autenticado.
        string? userIdClaim = User.FindFirstValue(
            ClaimTypes.NameIdentifier
        );

        if (!int.TryParse(userIdClaim, out int userId))
        {
            return ApiResponse.Unauthorized(
                "No se pudo identificar al usuario autenticado."
            );
        }

        // 2. Ejecutar la cancelación.
        CancelarPedidoResult result =
            await reservaService.CancelarPedidoAsync(id, userId);

        // 3. Manejar posibles errores.
        if (!result.Success)
        {
            return result.ErrorType switch
            {
                ServiceErrorType.NotFound =>
                    ApiResponse.NotFound(result.ErrorMessage!),

                ServiceErrorType.Conflict =>
                    ApiResponse.Conflict(result.ErrorMessage!),

                ServiceErrorType.Validation =>
                    ApiResponse.BadRequest(result.ErrorMessage!),

                _ => ApiResponse.ServerError()
            };
        }

        // 4. Devolver la cantidad liberada.
        return ApiResponse.Ok(
            new
            {
                result.CantidadLiberada
            },
            "Pedido cancelado y reservas pendientes liberadas correctamente."
        );
    }

    [HttpPost("{id:int}/despachos")]
    public async Task<IActionResult> RegistrarDespacho(
        int id,
        [FromBody] RegistrarDespachoRequest request)
    {
        string? userIdClaim = User.FindFirstValue(ClaimTypes.NameIdentifier);

        if (!int.TryParse(userIdClaim, out int userId))
        {
            return ApiResponse.Unauthorized(
                "No se pudo identificar al usuario autenticado."
            );
        }

        RegistrarDespachoResult result =
            await despachoService.RegistrarDespachoAsync(
                id,
                request,
                userId
            );

        if (!result.Success)
        {
            return result.ErrorType switch
            {
                ServiceErrorType.NotFound =>
                    ApiResponse.NotFound(result.ErrorMessage!),

                ServiceErrorType.Conflict =>
                    ApiResponse.Conflict(result.ErrorMessage!),

                ServiceErrorType.Validation =>
                    ApiResponse.BadRequest(result.ErrorMessage!),

                _ => ApiResponse.ServerError()
            };
        }

        return ApiResponse.Ok(
            new { },
            "Despacho registrado correctamente."
        );
    }
}
