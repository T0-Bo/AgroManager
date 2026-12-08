using AgroManager.Enums;

namespace AgroManager.DTOs.MovimientosInventario;

public class MovimientoInventarioFiltro
{
    public int? ProductoId { get; set; }

    public TipoMovimientoInventario? Tipo { get; set; }

    public DateTime? FechaDesde { get; set; }

    public DateTime? FechaHasta { get; set; }

    public int Pagina { get; set; } = 1;

    public int TamanioPagina { get; set; } = 10;
}