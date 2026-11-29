namespace AgroManager.DTOs.Proveedores;

public class ProveedorResponse
{
    public int Id { get; set; }

    public string Name { get; set; } = string.Empty;

    public string Documento { get; set; } = string.Empty;

    public string Telefono { get; set; } = string.Empty;

    public string? Email { get; set; }

    public string? Direccion { get; set; }

    public bool Activo { get; set; }
}