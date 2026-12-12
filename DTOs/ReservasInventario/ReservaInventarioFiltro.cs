
namespace AgroManager.DTOs.ReservasInventario;

public class ReservaInventarioFiltro
{
    public int? PedidoId { get; set; }
    public int? PedidoDetalleId { get; set; }
    public int? ProductoId { get; set; }
    public int? LotePalletId { get; set; }

    public int Pagina { get; set; } = 1;
    public int TamanioPagina { get; set; } = 10;
}
