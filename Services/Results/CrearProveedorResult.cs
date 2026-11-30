using AgroManager.Enums;

namespace AgroManager.Services.Results;

public class CrearProveedorResult
{
    public bool Success { get; init; }
    public string? ErrorMessage { get; init; }
    public ServiceErrorType? ErrorType { get; init; }

    public int? ProveedorId { get; init; }

    public static CrearProveedorResult Ok(int proveedorId)
    {
        return new CrearProveedorResult
        {
            Success = true,
            ProveedorId = proveedorId
        };
    }

    public static CrearProveedorResult Fail(
        string errorMessage,
        ServiceErrorType errorType)
    {
        return new CrearProveedorResult
        {
            Success = false,
            ErrorMessage = errorMessage,
            ErrorType = errorType
        };
    }
}