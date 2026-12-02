
using AgroManager.Enums;

namespace AgroManager.Services.Results;

public class ProductoEstadoResult
{
    public bool Success { get; init; }
    public string? ErrorMessage { get; init; }
    public ServiceErrorType? ErrorType { get; init; }

    public static ProductoEstadoResult Ok()
    {
        return new ProductoEstadoResult { Success = true };
    }

    public static ProductoEstadoResult Fail(
        string errorMessage,
        ServiceErrorType errorType)
    {
        return new ProductoEstadoResult
        {
            Success = false,
            ErrorMessage = errorMessage,
            ErrorType = errorType
        };
    }
}
