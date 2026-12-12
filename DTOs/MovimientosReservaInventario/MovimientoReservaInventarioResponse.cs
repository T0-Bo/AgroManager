
using AgroManager.Models;
using AgroManager.Enums;

namespace AgroManager.DTOs.MovimientosReservaInventario;

public class MovimientoReservaInventarioResponse
{
    public int Id { get; set; }

    public int ReservaInventarioId { get; set; }

    public int PedidoDetalleId { get; set; }
    public int PedidoId { get; set; }

    public int ProductoId { get; set; }
    public string ProductoNombre { get; set; } = null!;

    public int LotePalletId { get; set; }
    public string CodigoPallet { get; set; } = null!;

    public TipoMovimientoReserva TipoMovimiento { get; set; }

    public decimal Cantidad { get; set; }

    public DateTime Fecha { get; set; }

    public int UserId { get; set; }
    public string UsuarioNombre { get; set; } = null!;

    public string? Motivo { get; set; }

    public MovimientoReservaInventarioResponse(
        MovimientoReservaInventario movimiento)
    {
        Id = movimiento.Id;

        ReservaInventarioId = movimiento.ReservaInventarioId;

        PedidoDetalleId = movimiento.ReservaInventario.PedidoDetalleId;
        PedidoId = movimiento.ReservaInventario.PedidoDetalle.PedidoId;

        ProductoId = movimiento.ReservaInventario.PedidoDetalle.ProductId;
        ProductoNombre = movimiento.ReservaInventario.PedidoDetalle.Product.Name;

        LotePalletId = movimiento.ReservaInventario.LotePalletId;
        CodigoPallet = movimiento.ReservaInventario.LotePallet.CodigoPallet;

        TipoMovimiento = movimiento.TipoMovimiento;
        Cantidad = movimiento.Cantidad;
        Fecha = movimiento.Fecha;

        UserId = movimiento.UserId;
        UsuarioNombre = movimiento.User.Name;

        Motivo = movimiento.Motivo;
    }
}
