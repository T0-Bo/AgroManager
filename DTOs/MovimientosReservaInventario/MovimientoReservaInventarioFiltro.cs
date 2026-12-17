
using AgroManager.Enums;

namespace AgroManager.DTOs.MovimientosReservaInventario;

public class MovimientoReservaInventarioFiltro
{
    public int? ReservaInventarioId { get; set; }
    public int? PedidoId { get; set; }
    public int? UserId { get; set; }

    public TipoMovimientoReserva? TipoMovimiento { get; set; }

    public DateTime? FechaDesde { get; set; }
    public DateTime? FechaHasta { get; set; }

    public int Pagina { get; set; } = 1;
    public int TamanioPagina { get; set; } = 10;
}
