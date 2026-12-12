
namespace AgroManager.DTOs.ReservasInventario;

public class ReservaInventarioPaginadoResponse
{
    public int Pagina { get; set; }
    public int TamanioPagina { get; set; }
    public int TotalRegistros { get; set; }
    public int TotalPaginas { get; set; }

    public List<ReservaInventarioResponse> Reservas { get; set; } = new();
}
