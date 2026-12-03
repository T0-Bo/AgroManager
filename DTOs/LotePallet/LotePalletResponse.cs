using AgroManager.Models;
namespace AgroManager.DTOs;

public class LotePalletResponse
{
    public int Id { get; set; }
    public int ProductId { get; set; }
    public string ProductName { get; set; } = string.Empty;

    public string CodigoPallet { get; set; } = string.Empty;

    public decimal CantidadInicial { get; set; }
    public decimal CantidadActual { get; set; }

    public DateTime FechaIngreso { get; set; }
    public DateTime? FechaVencimiento { get; set; }

    public string? UbicacionAlmacen { get; set; }

    public bool Agotado { get; set; }

    public LotePalletResponse(LotePallet lote)
    {
        Id = lote.Id;
        ProductId = lote.ProductId;
        ProductName = lote.Product.Name;

        CodigoPallet = lote.CodigoPallet;

        CantidadInicial = lote.CantidadInicial;
        CantidadActual = lote.CantidadActual;

        FechaIngreso = lote.FechaIngreso;
        FechaVencimiento = lote.FechaVencimiento;

        UbicacionAlmacen = lote.UbicacionAlmacen;

        Agotado = lote.CantidadActual <= 0;
    }
}