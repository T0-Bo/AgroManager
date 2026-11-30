using System.ComponentModel.DataAnnotations;

namespace AgroManager.DTOs.EntregasProgramadas;

public class RegistrarRecepcionRequest
{
    [Required]
    [Range(0.01, double.MaxValue,
        ErrorMessage = "La cantidad recibida debe ser mayor que cero.")]
    public decimal Cantidad { get; set;}

    [Required]
    [StringLength(100, MinimumLength = 1)]
    public string CodigoPallet { get; set; } = string.Empty;

    [StringLength(100)]
    public string? UbicacionAlmacen { get; set; }

    public DateTime? FechaVencimiento { get; set; }

    [StringLength(500)]
    public string? Observaciones { get; set; }


}