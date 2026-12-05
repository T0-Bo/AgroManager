
using AgroManager.Enums;

namespace AgroManager.Services.Results;

public class EntregaProgramadaEstadoResult
{
    public bool Success { get; init; }
    public string? ErrorMessage { get; init; }
    public ServiceErrorType? ErrorType { get; init; }

    public static EntregaProgramadaEstadoResult Ok()
    {
        return new EntregaProgramadaEstadoResult
        {
            Success = true
        };
    }

    public static EntregaProgramadaEstadoResult Fail(
        string errorMessage,
        ServiceErrorType errorType)
    {
        return new EntregaProgramadaEstadoResult
        {
            Success = false,
            ErrorMessage = errorMessage,
            ErrorType = errorType
        };
    }
}
