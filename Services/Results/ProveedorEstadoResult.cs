using AgroManager.Enums;

namespace AgroManager.Services.Results;

public class ProveedorEstadoResult
{
    public bool Success { get; init; }
    public string? ErrorMessage { get; init; }
    public ServiceErrorType? ErrorType { get; init; }

    public static ProveedorEstadoResult Ok()
    {
        return new ProveedorEstadoResult { Success = true };
    }

    public static ProveedorEstadoResult Fail(
        string errorMessage,
        ServiceErrorType errorType)
    {
        return new ProveedorEstadoResult
        {
            Success = false,
            ErrorMessage = errorMessage,
            ErrorType = errorType
        };
    }
}