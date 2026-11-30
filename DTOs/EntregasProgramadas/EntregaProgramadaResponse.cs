using AgroManager.Enums;

namespace AgroManager.DTOs.EntregasProgramadas;

public class EntregaProgramadaResponse
{
    public int Id { get; set; }

    public int ProductoId { get; set; }
    public string ProductoNombre { get; set; } = string.Empty;

    public int ProveedorId { get; set; }
    public string ProveedorNombre { get; set; } = string.Empty;

    public decimal CantidadEsperada { get; set; }
    public decimal CantidadRecibida { get; set; }
    public decimal CantidadPendiente { get; set; }

    public DateTime FechaProgramada { get; set; }
    public DateTime? FechaRecepcion { get; set; }

    public EstadoEntregaProgramada Estado { get; set; }
}