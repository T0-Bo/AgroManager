
using AgroManager.Data;
using AgroManager.Enums;
using AgroManager.Helpers;
using AgroManager.Models;
using AgroManager.Services.Results;
using Microsoft.EntityFrameworkCore;
using AgroManager.DTOs.Despachos;
using AgroManager.Validators;

namespace AgroManager.Services;

public class PedidoDespachoService
{
    private readonly AppDbContext _db;

    public PedidoDespachoService(AppDbContext db)
    {
        _db = db;
    }
    private static bool PuedeDespacharse(EstadoPedido estado)
    {
        return estado is EstadoPedido.EnProceso
            or EstadoPedido.ParcialmenteEnviado;
    }
    private async Task<Pedido?> ObtenerPedidoParaDespachoAsync(int pedidoId)
    {
        return await _db.Pedidos
            .Include(p => p.PedidoDetalles)
                .ThenInclude(pd => pd.Product)
            .Include(p => p.PedidoDetalles)
                .ThenInclude(pd => pd.MovimientoInventarios)
            .FirstOrDefaultAsync(p => p.Id == pedidoId);
    }
    private static decimal ObtenerCantidadDespachada(PedidoDetalle detalle)
    {
        return detalle.MovimientoInventarios
            .Where(m => m.Tipo == TipoMovimientoInventario.Venta)
            .Sum(m => m.Cantidad);
    }

    private static decimal ObtenerCantidadPendiente(PedidoDetalle detalle)
    {
        decimal cantidadDespachada = ObtenerCantidadDespachada(detalle);

        return detalle.Cantidad - cantidadDespachada;
    }
    private static bool TieneDetallesRepetidos(
        IEnumerable<DetalleDespachoRequest> detalles)
    {
        return detalles
            .GroupBy(d => d.PedidoDetalleId)
            .Any(grupo => grupo.Count() > 1);
    }
    private static bool TodosLosDetallesPertenecenAlPedido(
        Pedido pedido,
        IEnumerable<DetalleDespachoRequest> detalles)
    {
        var pedidoDetalleIds = pedido.PedidoDetalles
            .Select(pd => pd.Id)
            .ToHashSet();

        return detalles.All(d =>
            pedidoDetalleIds.Contains(d.PedidoDetalleId));
    }
    private static bool CantidadDisponibleParaDespachar(
        PedidoDetalle detalle,
        decimal cantidadSolicitada)
    {
        decimal cantidadPendiente = ObtenerCantidadPendiente(detalle);

        return cantidadSolicitada <= cantidadPendiente;
    }
    private async Task<List<LotePallet>> ObtenerPalletsDisponiblesAsync(int productoId)
    {
        return await _db.LotePallets
            .Where(l =>
                l.ProductId == productoId &&
                l.CantidadActual > 0)
            .OrderBy(l => l.FechaVencimiento == null)
            .ThenBy(l => l.FechaVencimiento)
            .ThenBy(l => l.FechaIngreso)
            .ThenBy(l => l.Id)
            .ToListAsync();
    }
    private static List<(LotePallet Pallet, decimal Cantidad)> DistribuirCantidadEntrePallets(
        List<LotePallet> pallets,
        decimal cantidadSolicitada)
    {
        var distribucion = new List<(LotePallet Pallet, decimal Cantidad)>();

        decimal cantidadRestante = cantidadSolicitada;

        foreach (var pallet in pallets)
        {
            if (cantidadRestante <= 0)
                break;

            decimal cantidadADescontar = Math.Min(
                pallet.CantidadActual,
                cantidadRestante
            );

            distribucion.Add((pallet, cantidadADescontar));

            cantidadRestante -= cantidadADescontar;
        }

        return distribucion;
    }
    private static MovimientoInventario CrearMovimientoVenta(
        PedidoDetalle detalle,
        LotePallet pallet,
        decimal cantidad,
        int userId)
    {
        return new MovimientoInventario
        {
            ProductoId = detalle.ProductId,
            Tipo = TipoMovimientoInventario.Venta,
            Cantidad = cantidad,
            Fecha = DateTime.UtcNow,
            Motivo = "Despacho de pedido",
            PedidoDetalleId = detalle.Id,
            UserId = userId,
            LotePallet = pallet
        };
    }
    private void AplicarDistribucion(
        PedidoDetalle detalle,
        List<(LotePallet Pallet, decimal Cantidad)> distribucion,
        int userId)
    {
        foreach (var (pallet, cantidad) in distribucion)
        {
            pallet.CantidadActual -= cantidad;

            var movimiento = CrearMovimientoVenta(
                detalle,
                pallet,
                cantidad,
                userId
            );

            _db.MovimientoInventarios.Add(movimiento);
        }

        detalle.Version++;
    }

    private static string? ValidarCantidad(
        PedidoDetalle detalle,
        decimal cantidad)
    {
        return InventoryQuantityValidator.ValidateQuantity(
            cantidad,
            detalle.Product.Unit
        );
    }
    private static decimal CalcularStockDisponible(
        List<LotePallet> pallets)
    {
        return pallets.Sum(p => p.CantidadActual);
    }

    private static bool TieneCantidadesPendientes(Pedido pedido)
    {
        return pedido.PedidoDetalles.Any(detalle =>
            ObtenerCantidadPendiente(detalle) > 0
        );
    }

    public async Task<RegistrarDespachoResult> RegistrarDespachoAsync(
        int pedidoId,
        RegistrarDespachoRequest request,
        int userId)
    {
        await using var transaction = await _db.Database.BeginTransactionAsync();

        try
        {
        // 1. Buscar el pedido.
        Pedido? pedido = await ObtenerPedidoParaDespachoAsync(pedidoId);

        if (pedido is null)
        {
            return RegistrarDespachoResult.Fail(
                "El pedido no existe.",
                ServiceErrorType.NotFound
            );
        }

        // 2. Comprobar el estado del pedido.
        if (!PuedeDespacharse(pedido.Estado))
        {
            return RegistrarDespachoResult.Fail(
                "El pedido no se encuentra en un estado que permita despacharlo.",
                ServiceErrorType.Conflict
            );
        }

        // 3. Comprobar que no haya detalles repetidos.
        if (TieneDetallesRepetidos(request.Detalles))
        {
            return RegistrarDespachoResult.Fail(
                "No se puede repetir un detalle del pedido en el mismo despacho.",
                ServiceErrorType.Validation
            );
        }

        // 4. Comprobar que todos los detalles pertenezcan al pedido.
        if (!TodosLosDetallesPertenecenAlPedido(pedido, request.Detalles))
        {
            return RegistrarDespachoResult.Fail(
                "Uno o más detalles no pertenecen al pedido indicado.",
                ServiceErrorType.Validation
            );
        }

        // 5. Validar cantidades de cada detalle.
        foreach (var detalleRequest in request.Detalles)
        {
            PedidoDetalle detalle = pedido.PedidoDetalles
                .First(pd => pd.Id == detalleRequest.PedidoDetalleId);

            string? errorCantidad = ValidarCantidad(
                detalle,
                detalleRequest.Cantidad
            );

            if (errorCantidad is not null)
            {
                return RegistrarDespachoResult.Fail(
                    errorCantidad,
                    ServiceErrorType.Validation
                );
            }

            if (!CantidadDisponibleParaDespachar(
                detalle,
                detalleRequest.Cantidad))
            {
                return RegistrarDespachoResult.Fail(
                    $"La cantidad solicitada supera la cantidad pendiente del detalle {detalle.Id}.",
                    ServiceErrorType.Conflict
                );
            }
        }


        // 6. Obtener pallets y preparar las distribuciones.
        var distribuciones = new List<(
            PedidoDetalle Detalle,
            List<(LotePallet Pallet, decimal Cantidad)> Pallets
        )>();

        foreach (var detalleRequest in request.Detalles)
        {
            PedidoDetalle detalle = pedido.PedidoDetalles
                .First(pd => pd.Id == detalleRequest.PedidoDetalleId);

            List<LotePallet> pallets = await ObtenerPalletsDisponiblesAsync(
                detalle.ProductId
            );

            decimal stockDisponible = CalcularStockDisponible(pallets);

            if (detalleRequest.Cantidad > stockDisponible)
            {
                return RegistrarDespachoResult.Fail(
                    $"Stock insuficiente para el producto {detalle.Product.Name}. " +
                    $"Disponible: {stockDisponible}. Solicitado: {detalleRequest.Cantidad}.",
                    ServiceErrorType.Conflict
                );
            }

            var distribucion = DistribuirCantidadEntrePallets(
                pallets,
                detalleRequest.Cantidad
            );

            distribuciones.Add((detalle, distribucion));
        }


        // 7. Aplicar las distribuciones.
        foreach (var (detalle, pallets) in distribuciones)
        {
            AplicarDistribucion(
                detalle,
                pallets,
                userId
            );
        }
        // 8. Actualizar el estado del pedido.
        pedido.Estado = TieneCantidadesPendientes(pedido)
            ? EstadoPedido.ParcialmenteEnviado
            : EstadoPedido.Enviado;

        // 9. Guardar todos los cambios.
            await _db.SaveChangesAsync();

            await transaction.CommitAsync();

            return RegistrarDespachoResult.Ok();
        }
        catch (DbUpdateConcurrencyException)
        {
            await transaction.RollbackAsync();

            return RegistrarDespachoResult.Fail(
                "El stock fue modificado por otra operación. Actualizá la información e intentá nuevamente.",
                ServiceErrorType.Conflict
            );
        }
        catch
        {
            await transaction.RollbackAsync();
            throw;
        }
    }
}
