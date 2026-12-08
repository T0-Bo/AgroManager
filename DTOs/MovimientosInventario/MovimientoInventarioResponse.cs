using AgroManager.Models;
using AgroManager.Enums;

namespace AgroManager.DTOs.MovimientosInventario;

public class MovimientoInventarioResponse
{
    public int Id { get; set; }

    public int ProductoId { get; set; }
    public string ProductoNombre { get; set; } = null!;

    public TipoMovimientoInventario Tipo { get; set; }

    public decimal Cantidad { get; set; }

    public DateTime Fecha { get; set; }

    public string Motivo { get; set; } = null!;

    public int LotePalletId { get; set; }
    public string CodigoPallet { get; set; } = null!;

    public int UserId { get; set; }
    public string UsuarioNombre { get; set; } = null!;

    public int? PedidoDetalleId { get; set; }
    public int? EntregaProgramadaId { get; set; }

    public MovimientoInventarioResponse(MovimientoInventario movimiento)
    {
        Id = movimiento.Id;

        ProductoId = movimiento.ProductoId;
        ProductoNombre = movimiento.Product.Name;

        Tipo = movimiento.Tipo;
        Cantidad = movimiento.Cantidad;
        Fecha = movimiento.Fecha;
        Motivo = movimiento.Motivo;

        LotePalletId = movimiento.LotePalletId;
        CodigoPallet = movimiento.LotePallet.CodigoPallet;

        UserId = movimiento.UserId;
        UsuarioNombre = movimiento.User.Name;

        PedidoDetalleId = movimiento.PedidoDetalleId;
        EntregaProgramadaId = movimiento.EntregaProgramadaId;
    }
}