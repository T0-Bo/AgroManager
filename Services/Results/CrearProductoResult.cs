
using AgroManager.Enums;

namespace AgroManager.Services.Results;

public class CrearProductoResult
{
    public bool Success { get; init; }
    public string? ErrorMessage { get; init; }
    public ServiceErrorType? ErrorType { get; init; }

    public int? ProductoId { get; init; }

    public static CrearProductoResult Ok(int productoId)
    {
        return new CrearProductoResult
        {
            Success = true,
            ProductoId = productoId
        };
    }

    public static CrearProductoResult Fail(
        string errorMessage,
        ServiceErrorType errorType)
    {
        return new CrearProductoResult
        {
            Success = false,
            ErrorMessage = errorMessage,
            ErrorType = errorType
        };
    }
}
