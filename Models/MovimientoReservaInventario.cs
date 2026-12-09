
using AgroManager.Enums;

namespace AgroManager.Models;

public class MovimientoReservaInventario
{
    public int Id { get; set; }

    public int ReservaInventarioId { get; set; }
    public ReservaInventario ReservaInventario { get; set; } = null!;

    public TipoMovimientoReserva TipoMovimiento { get; set; }

    public decimal Cantidad { get; set; }

    public DateTime Fecha { get; set; } = DateTime.UtcNow;

    public int UserId { get; set; }
    public User User { get; set; } = null!;

    public string? Motivo { get; set; }
}
