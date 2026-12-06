
using AgroManager.Data;
using AgroManager.Models;
using Microsoft.EntityFrameworkCore;
using AgroManager.Enums;
using AgroManager.Validators;
using AgroManager.DTOs.EntregasProgramadas;
using AgroManager.Services.Results;

namespace AgroManager.Services;

public class EntregaProgramadaService
{
    private readonly AppDbContext _context;

    public EntregaProgramadaService(AppDbContext context)
    {
        _context = context;
    }


    public async Task<CrearEntregaProgramadaResult> CrearEntregaProgramadaAsync(
        CrearEntregaProgramadaRequest request)
    {
        var producto = await _context.Products
            .FirstOrDefaultAsync(p => p.Id == request.ProductoId);

        if (producto is null)
        {
            return CrearEntregaProgramadaResult.Fail(
                "El producto indicado no existe.",
                ServiceErrorType.NotFound
            );
        }
        if (!producto.IsActive)
        {
            return CrearEntregaProgramadaResult.Fail(
                "No se puede programar una entrega para un producto desactivado.",
                ServiceErrorType.Conflict
            );
        }
        var proveedor = await _context.Proveedores
            .FirstOrDefaultAsync(p => p.Id == request.ProveedorId);

        if (proveedor is null)
        {
            return CrearEntregaProgramadaResult.Fail(
                "El proveedor indicado no existe.",
                ServiceErrorType.NotFound
            );
        }

        if (!proveedor.Activo)
        {
            return CrearEntregaProgramadaResult.Fail(
                "No se puede programar una entrega para un proveedor inactivo.",
                ServiceErrorType.Conflict
            );
        }

        string? errorCantidad = InventoryQuantityValidator.ValidateQuantity(
            request.CantidadEsperada,
            producto.Unit
        );

        if (errorCantidad is not null)
        {
            return CrearEntregaProgramadaResult.Fail(
                errorCantidad,
                ServiceErrorType.Validation
            );
        }

        var entrega = new EntregaProgramada
        {
            ProductoId = producto.Id,
            ProveedorId = proveedor.Id,
            CantidadEsperada = request.CantidadEsperada,
            CantidadRecibida = 0,
            FechaProgramada = request.FechaProgramada,
            FechaRecepcion = null,
            Estado = EstadoEntregaProgramada.Programada
        };

        _context.EntregasProgramadas.Add(entrega);

        await _context.SaveChangesAsync();

        return CrearEntregaProgramadaResult.Ok(entrega.Id);
    }


    public async Task<EntregaProgramada?> GetEntregaParaRecepcionAsync(
        int entregaId)
    {
        return await _context.EntregasProgramadas
            .Include(e => e.Product)
            .Include(e => e.Proveedor)
            .FirstOrDefaultAsync(e => e.Id == entregaId);
    }

    public async Task<bool> ProveedorEstaActivoAsync(int entregaId)
    {
        var entrega = await GetEntregaParaRecepcionAsync(entregaId);

        if (entrega is null)
            return false;

        return entrega.Proveedor.Activo;
    }
    public bool PuedeRecibirMercaderia(EntregaProgramada entrega)
    {
        return entrega.Estado == EstadoEntregaProgramada.Programada ||
            entrega.Estado == EstadoEntregaProgramada.ParcialmenteRecibida;
    }
    public bool PuedeCancelarEntrega(EntregaProgramada entrega)
    {
        return entrega.Estado == EstadoEntregaProgramada.Programada ||
            entrega.Estado == EstadoEntregaProgramada.ParcialmenteRecibida;
    }

    public decimal CalcularCantidadPendiente(EntregaProgramada entrega)
    {
        return entrega.CantidadEsperada - entrega.CantidadRecibida;
    }

    public string? ValidarCantidad(
        decimal cantidad,
        EntregaProgramada entrega)
    {
        return InventoryQuantityValidator.ValidateQuantity(
            cantidad,
            entrega.Product.Unit
        );
    }

    public async Task<RecepcionResult> RegistrarRecepcionAsync(
        int entregaId,
        RegistrarRecepcionRequest request,
        int userId)
    {
        var entrega = await GetEntregaParaRecepcionAsync(entregaId);

        if (entrega is null)
        {
            return RecepcionResult.Fail(
                "La entrega programada no existe.",
                ServiceErrorType.NotFound
            );
        }
        if (!entrega.Proveedor.Activo)
        {
            return RecepcionResult.Fail(
                "No se puede registrar la recepción porque el proveedor está inactivo.",
                ServiceErrorType.Conflict
            );
        }
        if (!PuedeRecibirMercaderia(entrega))
        {
            return RecepcionResult.Fail(
                "La entrega no permite registrar nuevas recepciones.",
                ServiceErrorType.Conflict
            );
        }

        decimal cantidadPendiente = CalcularCantidadPendiente(entrega);

        if (request.Cantidad > cantidadPendiente)
        {
            return RecepcionResult.Fail(
                $"La cantidad recibida supera la cantidad pendiente. Pendiente: {cantidadPendiente}.",
                ServiceErrorType.Conflict
            );
        }
        string? errorCantidad = ValidarCantidad(request.Cantidad, entrega);

        if (errorCantidad is not null)
        {
            return RecepcionResult.Fail(
                errorCantidad,
                ServiceErrorType.Validation
            );
        }
        var nuevoLote = new LotePallet
        {
            ProductId = entrega.ProductoId,
            CodigoPallet = request.CodigoPallet,
            CantidadInicial = request.Cantidad,
            CantidadActual = request.Cantidad,
            FechaIngreso = DateTime.UtcNow,
            FechaVencimiento = request.FechaVencimiento,
            UbicacionAlmacen = request.UbicacionAlmacen
        };
        var nuevoMovimiento = new MovimientoInventario
        {
            ProductoId = entrega.ProductoId,
            Tipo = TipoMovimientoInventario.Compra,
            Cantidad = request.Cantidad,
            Fecha = DateTime.UtcNow,
            Motivo = request.Observaciones ?? "Recepción de mercadería",
            EntregaProgramadaId = entrega.Id,
            UserId = userId,
            LotePallet = nuevoLote
        };

        _context.LotePallets.Add(nuevoLote);
        _context.MovimientoInventarios.Add(nuevoMovimiento);

        entrega.CantidadRecibida += request.Cantidad;

        if (entrega.CantidadRecibida >= entrega.CantidadEsperada)
        {
            entrega.Estado = EstadoEntregaProgramada.Recibida;
            entrega.FechaRecepcion = DateTime.UtcNow;
        }
        else
        {
            entrega.Estado = EstadoEntregaProgramada.ParcialmenteRecibida;
        }
        await _context.SaveChangesAsync();

        return RecepcionResult.Ok(
            nuevoLote.Id,
            nuevoMovimiento.Id,
            request.Cantidad,
            CalcularCantidadPendiente(entrega),
            entrega.Estado
        );
    }


    public async Task<EntregaProgramadaEstadoResult>
        CancelarEntregaProgramadaAsync(int entregaId)
    {
        var entrega = await _context.EntregasProgramadas
            .FirstOrDefaultAsync(e => e.Id == entregaId);

        if (entrega is null)
        {
            return EntregaProgramadaEstadoResult.Fail(
                "La entrega programada no existe.",
                ServiceErrorType.NotFound
            );
        }

        if (!PuedeRecibirMercaderia(entrega))
        {
            return EntregaProgramadaEstadoResult.Fail(
                "La entrega no puede cancelarse porque su estado actual no lo permite.",
                ServiceErrorType.Conflict
            );
        }

        entrega.Estado = EstadoEntregaProgramada.Cancelada;

        await _context.SaveChangesAsync();

        return EntregaProgramadaEstadoResult.Ok();
    }


    public async Task<List<EntregaProgramadaResponse>>
    ObtenerEntregasProgramadasAsync()
    {
        return await _context.EntregasProgramadas
            .OrderBy(e => e.FechaProgramada)
            .Select(e => new EntregaProgramadaResponse
            {
                Id = e.Id,
                ProductoId = e.ProductoId,
                ProductoNombre = e.Product.Name,
                ProveedorId = e.ProveedorId,
                ProveedorNombre = e.Proveedor.Name,
                CantidadEsperada = e.CantidadEsperada,
                CantidadRecibida = e.CantidadRecibida,
                CantidadPendiente = e.CantidadEsperada - e.CantidadRecibida,
                FechaProgramada = e.FechaProgramada,
                FechaRecepcion = e.FechaRecepcion,
                Estado = e.Estado
            })
            .ToListAsync();
    }

    public async Task<EntregaProgramadaResponse?> ObtenerEntregaProgramadaPorIdAsync(
    int id)
    {
        return await _context.EntregasProgramadas
            .Where(e => e.Id == id)
            .Select(e => new EntregaProgramadaResponse
            {
                Id = e.Id,
                ProductoId = e.ProductoId,
                ProductoNombre = e.Product.Name,
                ProveedorId = e.ProveedorId,
                ProveedorNombre = e.Proveedor.Name,
                CantidadEsperada = e.CantidadEsperada,
                CantidadRecibida = e.CantidadRecibida,
                CantidadPendiente = e.CantidadEsperada - e.CantidadRecibida,
                FechaProgramada = e.FechaProgramada,
                FechaRecepcion = e.FechaRecepcion,
                Estado = e.Estado
            })
            .FirstOrDefaultAsync();
    }
}
