
namespace AgroManager.DTOs.MovimientosReservaInventario;

public class MovimientoReservaInventarioPaginadoResponse
{
    public int Pagina { get; set; }
    public int TamanioPagina { get; set; }
    public int TotalRegistros { get; set; }
    public int TotalPaginas { get; set; }

    public List<MovimientoReservaInventarioResponse> Movimientos { get; set; }
        = new();
}
