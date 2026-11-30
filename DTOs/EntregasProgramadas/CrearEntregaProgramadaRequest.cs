
using System.ComponentModel.DataAnnotations;

namespace AgroManager.DTOs.EntregasProgramadas;

public class CrearEntregaProgramadaRequest
{
    [Required]
    [Range(1, int.MaxValue,
        ErrorMessage = "Debe seleccionar un producto válido.")]
    public int ProductoId { get; set; }

    [Required]
    [Range(1, int.MaxValue,
        ErrorMessage = "Debe seleccionar un proveedor válido.")]
    public int ProveedorId { get; set; }

    [Required]
    [Range(0.01, double.MaxValue,
        ErrorMessage = "La cantidad esperada debe ser mayor que cero.")]
    public decimal CantidadEsperada { get; set; }

    [Required]
    public DateTime FechaProgramada { get; set; }
}
