
using AgroManager.Enums;

namespace AgroManager.Services.Results;

public class RegistrarDespachoResult
{
    public bool Success { get; init; }
    public string? ErrorMessage { get; init; }
    public ServiceErrorType? ErrorType { get; init; }

    public static RegistrarDespachoResult Ok()
    {
        return new RegistrarDespachoResult
        {
            Success = true
        };
    }

    public static RegistrarDespachoResult Fail(
        string errorMessage,
        ServiceErrorType errorType)
    {
        return new RegistrarDespachoResult
        {
            Success = false,
            ErrorMessage = errorMessage,
            ErrorType = errorType
        };
    }
}
