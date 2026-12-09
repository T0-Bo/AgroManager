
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

    private async Task<List<ReservaInventario>> ObtenerReservasParaDespachoAsync(
        IEnumerable<int> pedidoDetalleIds)
    {
        var ids = pedidoDetalleIds.ToList();

        return await _db.ReservasInventario
            .Where(r =>
                ids.Contains(r.PedidoDetalleId) &&
                r.CantidadReservada >
                    r.CantidadDespachada + r.CantidadLiberada)
            .Include(r => r.LotePallet)
            .OrderBy(r => r.LotePallet.FechaVencimiento == null)
            .ThenBy(r => r.LotePallet.FechaVencimiento)
            .ThenBy(r => r.LotePallet.FechaIngreso)
            .ThenBy(r => r.LotePallet.Id)
            .ToListAsync();
    }

    private static List<(ReservaInventario Reserva, decimal Cantidad)>
        DistribuirCantidadEntreReservas(
            List<ReservaInventario> reservas,
            int pedidoDetalleId,
            decimal cantidadSolicitada)
    {
        var distribucion = new List<(ReservaInventario Reserva, decimal Cantidad)>();

        decimal cantidadRestante = cantidadSolicitada;

        foreach (var reserva in reservas.Where(
            r => r.PedidoDetalleId == pedidoDetalleId))
        {
            if (cantidadRestante <= 0)
                break;

            decimal cantidadAConsumir = Math.Min(
                reserva.CantidadPendiente,
                cantidadRestante
            );

            if (cantidadAConsumir <= 0)
                continue;

            distribucion.Add((reserva, cantidadAConsumir));

            cantidadRestante -= cantidadAConsumir;
        }

        return distribucion;
    }
    private void AplicarDistribucionReservas(
        PedidoDetalle detalle,
        List<(ReservaInventario Reserva, decimal Cantidad)> distribucion,
        int userId)
    {
        foreach (var (reserva, cantidad) in distribucion)
        {
            // Actualizamos la cantidad pendiente de la reserva.
            reserva.CantidadDespachada += cantidad;

            // Descontamos el stock físico del pallet.
            reserva.LotePallet.CantidadActual -= cantidad;

            // Indicamos que cambió el estado de las reservas del pallet.
            reserva.LotePallet.VersionReservas++;

            // Registramos el movimiento de auditoría de la reserva.
            var movimientoReserva = new MovimientoReservaInventario
            {
                ReservaInventario = reserva,
                TipoMovimiento = TipoMovimientoReserva.Despacho,
                Cantidad = cantidad,
                Fecha = DateTime.UtcNow,
                UserId = userId,
                Motivo = "Consumo de reserva por despacho"
            };

            _db.MovimientosReservaInventario.Add(movimientoReserva);

            // Registramos también la salida física por venta.
            var movimientoInventario = CrearMovimientoVenta(
                detalle,
                reserva.LotePallet,
                cantidad,
                userId
            );

            _db.MovimientoInventarios.Add(movimientoInventario);
        }

        // Actualizamos la versión del detalle por concurrencia.
        detalle.Version++;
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

    private static string? ValidarCantidad(
        PedidoDetalle detalle,
        decimal cantidad)
    {
        return InventoryQuantityValidator.ValidateQuantity(
            cantidad,
            detalle.Product.Unit
        );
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


        // 6. Obtener reservas pendientes y preparar las distribuciones.
        var reservas = await ObtenerReservasParaDespachoAsync(
            request.Detalles.Select(d => d.PedidoDetalleId)
        );

        var distribuciones = new List<(
            PedidoDetalle Detalle,
            List<(ReservaInventario Reserva, decimal Cantidad)> Reservas
        )>();

        foreach (var detalleRequest in request.Detalles)
        {
            PedidoDetalle detalle = pedido.PedidoDetalles
                .First(pd => pd.Id == detalleRequest.PedidoDetalleId);

            decimal cantidadReservadaPendiente = reservas
                .Where(r => r.PedidoDetalleId == detalle.Id)
                .Sum(r => r.CantidadPendiente);

            if (detalleRequest.Cantidad > cantidadReservadaPendiente)
            {
                return RegistrarDespachoResult.Fail(
                    $"No hay suficiente cantidad reservada para despachar el detalle {detalle.Id}. " +
                    $"Reservado pendiente: {cantidadReservadaPendiente}. " +
                    $"Solicitado: {detalleRequest.Cantidad}.",
                    ServiceErrorType.Conflict
                );
            }

            var distribucion = DistribuirCantidadEntreReservas(
                reservas,
                detalle.Id,
                detalleRequest.Cantidad
            );

            distribuciones.Add((detalle, distribucion));
        }

        // 7. Aplicar las distribuciones sobre las reservas.
        foreach (var (detalle, reservasDetalle) in distribuciones)
        {
            AplicarDistribucionReservas(
                detalle,
                reservasDetalle,
                userId
            );
        }
            // 8. Actualizar el estado del pedido.
            pedido.Estado = TieneCantidadesPendientes(pedido)
                ? EstadoPedido.ParcialmenteEnviado
                : EstadoPedido.Enviado;

            pedido.Version++;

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
