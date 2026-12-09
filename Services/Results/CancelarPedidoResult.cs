
using AgroManager.Enums;

namespace AgroManager.Services.Results;

public class CancelarPedidoResult
{
    public bool Success { get; init; }
    public string? ErrorMessage { get; init; }
    public ServiceErrorType? ErrorType { get; init; }
    public decimal CantidadLiberada { get; init; }

    public static CancelarPedidoResult Ok(decimal cantidadLiberada)
    {
        return new CancelarPedidoResult
        {
            Success = true,
            CantidadLiberada = cantidadLiberada
        };
    }

    public static CancelarPedidoResult Fail(
        string errorMessage,
        ServiceErrorType errorType)
    {
        return new CancelarPedidoResult
        {
            Success = false,
            ErrorMessage = errorMessage,
            ErrorType = errorType
        };
    }
}
