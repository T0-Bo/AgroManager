
using AgroManager.Models;

namespace AgroManager.DTOs.ReservasInventario;

public class ReservaInventarioResponse
{
    public int Id { get; set; }

    public int PedidoDetalleId { get; set; }
    public int PedidoId { get; set; }

    public int ProductoId { get; set; }
    public string ProductoNombre { get; set; } = null!;

    public int LotePalletId { get; set; }
    public string CodigoPallet { get; set; } = null!;

    public decimal CantidadReservada { get; set; }
    public decimal CantidadDespachada { get; set; }
    public decimal CantidadLiberada { get; set; }
    public decimal CantidadPendiente { get; set; }

    public ReservaInventarioResponse(ReservaInventario reserva)
    {
        Id = reserva.Id;

        PedidoDetalleId = reserva.PedidoDetalleId;
        PedidoId = reserva.PedidoDetalle.PedidoId;

        ProductoId = reserva.PedidoDetalle.ProductId;
        ProductoNombre = reserva.PedidoDetalle.Product.Name;

        LotePalletId = reserva.LotePalletId;
        CodigoPallet = reserva.LotePallet.CodigoPallet;

        CantidadReservada = reserva.CantidadReservada;
        CantidadDespachada = reserva.CantidadDespachada;
        CantidadLiberada = reserva.CantidadLiberada;
        CantidadPendiente = reserva.CantidadPendiente;
    }
}
