using System.ComponentModel.DataAnnotations;

namespace AgroManager.DTOs.Proveedores;

public class ActualizarProveedorRequest
{
    [Required]
    [StringLength(150, MinimumLength = 2)]
    public string Name { get; set; } = string.Empty;

    [Required]
    [StringLength(30, MinimumLength = 3)]
    public string Documento { get; set; } = string.Empty;

    [Required]
    [StringLength(30, MinimumLength = 6)]
    public string Telefono { get; set; } = string.Empty;

    [EmailAddress]
    [StringLength(150)]
    public string? Email { get; set; }

    [StringLength(250)]
    public string? Direccion { get; set; }
}