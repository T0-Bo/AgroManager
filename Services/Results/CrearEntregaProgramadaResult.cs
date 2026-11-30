
namespace AgroManager.Services.Results;
using AgroManager.Enums;
public class CrearEntregaProgramadaResult
{
    public bool Success { get; init; }
    public string? ErrorMessage { get; init; }
    public ServiceErrorType? ErrorType { get; init; }

    public int? EntregaProgramadaId { get; init; }

    public static CrearEntregaProgramadaResult Ok(int entregaProgramadaId)
    {
        return new CrearEntregaProgramadaResult
        {
            Success = true,
            EntregaProgramadaId = entregaProgramadaId
        };
    }

    public static CrearEntregaProgramadaResult Fail(
        string errorMessage,
        ServiceErrorType errorType)
    {
        return new CrearEntregaProgramadaResult
        {
            Success = false,
            ErrorMessage = errorMessage,
            ErrorType = errorType
        };
    }
}
