namespace AgroManager.DTOs.MovimientosInventario;

public class MovimientoInventarioPaginadoResponse
{
    public int Pagina { get; set; }

    public int TamanioPagina { get; set; }

    public int TotalRegistros { get; set; }

    public int TotalPaginas { get; set; }

    public List<MovimientoInventarioResponse> Movimientos { get; set; } = [];
}