
namespace AgroManager.Models;

public class ReservaInventario
{
    public int Id { get; set; }

    public int PedidoDetalleId { get; set; }
    public PedidoDetalle PedidoDetalle { get; set; } = null!;

    public int LotePalletId { get; set; }
    public LotePallet LotePallet { get; set; } = null!;

    public decimal CantidadReservada { get; set; }
    public decimal CantidadDespachada { get; set; }
    public decimal CantidadLiberada { get; set; }
    public decimal CantidadPendiente =>
    CantidadReservada - CantidadDespachada - CantidadLiberada;
    public ICollection<MovimientoReservaInventario> Movimientos
        { get; set; } = new List<MovimientoReservaInventario>();
}
