
using System.ComponentModel.DataAnnotations;

namespace AgroManager.DTOs.Despachos;

public class RegistrarDespachoRequest
{
    [Required]
    [MinLength(1, ErrorMessage = "El despacho debe contener al menos un producto.")]
    public List<DetalleDespachoRequest> Detalles { get; set; } = new();
}

public class DetalleDespachoRequest
{
    [Range(1, int.MaxValue)]
    public int PedidoDetalleId { get; set; }

    [Range(
        typeof(decimal),
        "0.01",
        "999999999",
        ParseLimitsInInvariantCulture = true
    )]
    public decimal Cantidad { get; set; }
}
