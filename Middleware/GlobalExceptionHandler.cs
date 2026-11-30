
using AgroManager.Helpers;
using Microsoft.AspNetCore.Diagnostics;

namespace AgroManager.Middleware;

public class GlobalExceptionHandler : IExceptionHandler
{
    private readonly ILogger<GlobalExceptionHandler> _logger;

    public GlobalExceptionHandler(
        ILogger<GlobalExceptionHandler> logger)
    {
        _logger = logger;
    }

    public async ValueTask<bool> TryHandleAsync(
        HttpContext httpContext,
        Exception exception,
        CancellationToken cancellationToken)
    {
        _logger.LogError(
            exception,
            "Se produjo una excepción no controlada."
        );

        var response = new ApiResponseEnvelope
        {
            Success = false,
            Message = "Error interno del servidor.",
            Data = null,
            StatusCode = StatusCodes.Status500InternalServerError
        };

        httpContext.Response.StatusCode =
            StatusCodes.Status500InternalServerError;

        await httpContext.Response.WriteAsJsonAsync(
            response,
            cancellationToken
        );

        return true;
    }
}
