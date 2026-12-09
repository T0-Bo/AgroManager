using AgroManager.Data;
using AgroManager.Enums;
using AgroManager.Models;
using AgroManager.Services.Results;
using Microsoft.EntityFrameworkCore;

namespace AgroManager.Services;

public class PedidoReservaService
{
    private readonly AppDbContext _db;

    public PedidoReservaService(AppDbContext db)
    {
        _db = db;
    }

    private async Task<List<LotePallet>> ObtenerPalletsParaReservaAsync(
        int productoId)
    {
        return await _db.LotePallets
            .Where(l =>
                l.ProductId == productoId &&
                l.CantidadActual > 0)
            .Include(l => l.ReservasInventario)
            .OrderBy(l => l.FechaVencimiento == null)
            .ThenBy(l => l.FechaVencimiento)
            .ThenBy(l => l.FechaIngreso)
            .ThenBy(l => l.Id)
            .ToListAsync();
    }

    private static List<(LotePallet Pallet, decimal Cantidad)>
        DistribuirStockDisponible(
            List<LotePallet> pallets,
            decimal cantidadSolicitada)
    {
        var distribucion = new List<(LotePallet Pallet, decimal Cantidad)>();

        decimal cantidadRestante = cantidadSolicitada;

        foreach (var pallet in pallets)
        {
            if (cantidadRestante <= 0)
                break;

            decimal cantidadReservada = pallet.ReservasInventario
                .Sum(r => r.CantidadPendiente);

            decimal stockDisponible = pallet.CantidadActual - cantidadReservada;

            if (stockDisponible <= 0)
                continue;

            decimal cantidadAReservar = Math.Min(
                stockDisponible,
                cantidadRestante
            );

            distribucion.Add((pallet, cantidadAReservar));

            cantidadRestante -= cantidadAReservar;
        }

        return distribucion;
    }
    private void AplicarDistribucion(
        PedidoDetalle detalle,
        List<(LotePallet Pallet, decimal Cantidad)> distribucion,
        int userId)
    {
        foreach (var (pallet, cantidad) in distribucion)
        {
            // 1. Crear la reserva.
            var reserva = new ReservaInventario
            {
                PedidoDetalleId = detalle.Id,
                LotePalletId = pallet.Id,
                CantidadReservada = cantidad
            };

            // 2. Registrar la reserva.
            _db.ReservasInventario.Add(reserva);

            // 3. Registrar el movimiento de auditoría.
            var movimiento = new MovimientoReservaInventario
            {
                ReservaInventario = reserva,
                TipoMovimiento = TipoMovimientoReserva.Reserva,
                Cantidad = cantidad,
                Fecha = DateTime.UtcNow,
                UserId = userId,
                Motivo = "Reserva de stock para pedido"
            };

            _db.MovimientosReservaInventario.Add(movimiento);

            // 4. Actualizar la versión de reservas del pallet.
            pallet.VersionReservas++;
        }
    }

    private decimal LiberarReserva(
        ReservaInventario reserva,
        int userId,
        string motivo)
    {
        // 1. Calcular cuánto queda realmente reservado.
        decimal cantidadPendiente = reserva.CantidadPendiente;

        if (cantidadPendiente <= 0)
            return 0;

        // 2. Marcar esa cantidad como liberada.
        reserva.CantidadLiberada += cantidadPendiente;

        // 3. Actualizar la versión para detectar modificaciones concurrentes.
        reserva.LotePallet.VersionReservas++;

        // 4. Registrar el movimiento de auditoría.
        var movimiento = new MovimientoReservaInventario
        {
            ReservaInventario = reserva,
            TipoMovimiento = TipoMovimientoReserva.Liberacion,
            Cantidad = cantidadPendiente,
            Fecha = DateTime.UtcNow,
            UserId = userId,
            Motivo = motivo
        };

        _db.MovimientosReservaInventario.Add(movimiento);

        return cantidadPendiente;
    }

    public async Task<ReservarPedidoResult> ReservarPedidoAsync(
        int pedidoId,
        int userId)
    {
        await using var transaction =
            await _db.Database.BeginTransactionAsync();

        try
        {
            // 1. Obtener el pedido y sus detalles.
            var pedido = await _db.Pedidos
                .Include(p => p.PedidoDetalles)
                .FirstOrDefaultAsync(p => p.Id == pedidoId);

            if (pedido is null)
            {
                return ReservarPedidoResult.Fail(
                    "El pedido no existe.",
                    ServiceErrorType.NotFound
                );
            }

            // 2. Validar el estado.
            if (pedido.Estado != EstadoPedido.Pendiente)
            {
                return ReservarPedidoResult.Fail(
                    "Solamente se pueden reservar pedidos pendientes.",
                    ServiceErrorType.Conflict
                );
            }

            if (pedido.PedidoDetalles.Count == 0)
            {
                return ReservarPedidoResult.Fail(
                    "El pedido no tiene detalles para reservar.",
                    ServiceErrorType.Validation
                );
            }

            decimal totalReservado = 0;
            decimal totalPendiente = 0;

            // 3. Procesar cada detalle.
            foreach (var detalle in pedido.PedidoDetalles)
            {
                var pallets = await ObtenerPalletsParaReservaAsync(
                    detalle.ProductId
                );

                var distribucion = DistribuirStockDisponible(
                    pallets,
                    detalle.Cantidad
                );

                // 4. Registrar las reservas calculadas.
                AplicarDistribucion(
                    detalle,
                    distribucion,
                    userId
                );

                decimal cantidadReservada = distribucion.Sum(
                    d => d.Cantidad
                );

                totalReservado += cantidadReservada;
                totalPendiente += detalle.Cantidad - cantidadReservada;
            }

            // 5. Confirmar el pedido.
            pedido.Estado = EstadoPedido.Confirmado;
            pedido.Version++;

            // 6. Guardar y confirmar la transacción.
            await _db.SaveChangesAsync();
            await transaction.CommitAsync();

            return ReservarPedidoResult.Ok(
                totalReservado,
                totalPendiente
            );
        }
        catch (DbUpdateConcurrencyException)
        {
            await transaction.RollbackAsync();

            return ReservarPedidoResult.Fail(
                "El stock reservado fue modificado por otra operación. Intentá nuevamente.",
                ServiceErrorType.Conflict
            );
        }
        catch
        {
            await transaction.RollbackAsync();
            throw;
        }
    }

    public async Task<CancelarPedidoResult> CancelarPedidoAsync(
        int pedidoId,
        int userId)
    {
        await using var transaction =
            await _db.Database.BeginTransactionAsync();

        try
        {
            // 1. Obtener el pedido, sus detalles y sus reservas.
            var pedido = await _db.Pedidos
                .Include(p => p.PedidoDetalles)
                    .ThenInclude(d => d.ReservasInventario)
                        .ThenInclude(r => r.LotePallet)
                .FirstOrDefaultAsync(p => p.Id == pedidoId);

            if (pedido is null)
            {
                return CancelarPedidoResult.Fail(
                    "El pedido no existe.",
                    ServiceErrorType.NotFound
                );
            }

            // 2. Validar que el pedido pueda cancelarse.
            bool puedeCancelarse = pedido.Estado is
                EstadoPedido.Pendiente or
                EstadoPedido.Confirmado or
                EstadoPedido.EnProceso or
                EstadoPedido.ParcialmenteEnviado;

            if (!puedeCancelarse)
            {
                return CancelarPedidoResult.Fail(
                    "El pedido no se encuentra en un estado que permita cancelarlo.",
                    ServiceErrorType.Conflict
                );
            }

            decimal totalLiberado = 0;

            // 3. Liberar las cantidades pendientes de cada reserva.
            foreach (var detalle in pedido.PedidoDetalles)
            {
                foreach (var reserva in detalle.ReservasInventario)
                {
                    totalLiberado += LiberarReserva(
                        reserva,
                        userId,
                        "Liberación de reserva por cancelación del pedido"
                    );
                }
            }

            // 4. Cambiar el estado del pedido.
            pedido.Estado = EstadoPedido.Cancelado;
            pedido.Version++;

            // 5. Guardar todos los cambios y confirmar.
            await _db.SaveChangesAsync();
            await transaction.CommitAsync();

            return CancelarPedidoResult.Ok(totalLiberado);
        }
        catch (DbUpdateConcurrencyException)
        {
            await transaction.RollbackAsync();

            return CancelarPedidoResult.Fail(
                "Las reservas del pedido fueron modificadas por otra operación. Intentá nuevamente.",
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