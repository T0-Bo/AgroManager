
using AgroManager.Enums;

namespace AgroManager.Services.Results;

public class ReservarPedidoResult
{
    public bool Success { get; init; }
    public string? ErrorMessage { get; init; }
    public ServiceErrorType? ErrorType { get; init; }

    public decimal CantidadReservada { get; init; }
    public decimal CantidadPendiente { get; init; }

    public static ReservarPedidoResult Ok(
        decimal cantidadReservada,
        decimal cantidadPendiente)
    {
        return new ReservarPedidoResult
        {
            Success = true,
            CantidadReservada = cantidadReservada,
            CantidadPendiente = cantidadPendiente
        };
    }

    public static ReservarPedidoResult Fail(
        string errorMessage,
        ServiceErrorType errorType)
    {
        return new ReservarPedidoResult
        {
            Success = false,
            ErrorMessage = errorMessage,
            ErrorType = errorType
        };
    }
}
