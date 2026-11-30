using AgroManager.Enums;

namespace AgroManager.Services.Results;

public class RecepcionResult
{
    public bool Success { get; init; }
    public string? ErrorMessage { get; init; }
    public ServiceErrorType? ErrorType { get; init; }

    public int? LotePalletId { get; init; }
    public int? MovimientoInventarioId { get; init; }
    public decimal? CantidadRecibida { get; init; }
    public decimal? CantidadPendiente { get; init; }
    public EstadoEntregaProgramada? EstadoEntrega { get; init; }

    public static RecepcionResult Ok(
        int lotePalletId,
        int movimientoInventarioId,
        decimal cantidadRecibida,
        decimal cantidadPendiente,
        EstadoEntregaProgramada estadoEntrega)
    {
        return new RecepcionResult
        {
            Success = true,
            LotePalletId = lotePalletId,
            MovimientoInventarioId = movimientoInventarioId,
            CantidadRecibida = cantidadRecibida,
            CantidadPendiente = cantidadPendiente,
            EstadoEntrega = estadoEntrega
        };
    }

    public static RecepcionResult Fail(
        string errorMessage,
        ServiceErrorType errorType)
    {
        return new RecepcionResult
        {
            Success = false,
            ErrorMessage = errorMessage,
            ErrorType = errorType
        };
    }
}