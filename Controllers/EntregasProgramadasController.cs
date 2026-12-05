using AgroManager.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using AgroManager.DTOs.EntregasProgramadas;
using AgroManager.Helpers;
using AgroManager.Enums;
using System.Security.Claims;
using AgroManager.Services.Results;

namespace AgroManager.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class EntregasProgramadasController : ControllerBase
{
    private readonly EntregaProgramadaService _entregaService;

    public EntregasProgramadasController(
        EntregaProgramadaService entregaService)
    {
        _entregaService = entregaService;
    }
    [HttpGet]
    public async Task<IActionResult> ObtenerEntregasProgramadas()
    {
        var entregas = await _entregaService.ObtenerEntregasProgramadasAsync();

        return ApiResponse.Ok(entregas);
    }

    [HttpGet("{id:int}")]
    public async Task<IActionResult> ObtenerEntregaProgramadaPorId(int id)
    {
        var entrega = await _entregaService.ObtenerEntregaProgramadaPorIdAsync(id);

        if (entrega is null)
        {
            return ApiResponse.NotFound(
                "La entrega programada no existe."
            );
        }

        return ApiResponse.Ok(entrega);
    }

    [HttpPost]
    public async Task<IActionResult> CrearEntregaProgramada(
        [FromBody] CrearEntregaProgramadaRequest request)
    {
        CrearEntregaProgramadaResult result =
            await _entregaService.CrearEntregaProgramadaAsync(request);

        if (!result.Success)
        {
            return result.ErrorType switch
            {
                ServiceErrorType.NotFound =>
                    ApiResponse.NotFound(result.ErrorMessage!),

                ServiceErrorType.Conflict =>
                    ApiResponse.Conflict(result.ErrorMessage!),

                ServiceErrorType.Validation =>
                    ApiResponse.BadRequest(result.ErrorMessage!),

                _ => ApiResponse.ServerError()
            };
        }

        return ApiResponse.Created(
            new
            {
                EntregaProgramadaId = result.EntregaProgramadaId
            },
            "Entrega programada creada correctamente."
        );
    }

    [HttpPost("{id:int}/recepciones")]
    public async Task<IActionResult> RegistrarRecepcion(
        int id,
        [FromBody] RegistrarRecepcionRequest request)
    {
        string? userIdClaim = User.FindFirstValue(
            ClaimTypes.NameIdentifier
        );

        if (!int.TryParse(userIdClaim, out int userId))
        {
            return ApiResponse.Unauthorized(
                "No se pudo identificar al usuario autenticado."
            );
        }

        RecepcionResult result = await _entregaService.RegistrarRecepcionAsync(
            id,
            request,
            userId
        );

        if (!result.Success)
        {
            return result.ErrorType switch
            {
                ServiceErrorType.NotFound =>
                    ApiResponse.NotFound(result.ErrorMessage!),

                ServiceErrorType.Conflict =>
                    ApiResponse.Conflict(result.ErrorMessage!),

                ServiceErrorType.Validation =>
                    ApiResponse.BadRequest(result.ErrorMessage!),

                _ => ApiResponse.ServerError()
            };
        }

        return ApiResponse.Created(
            new
            {
                LotePalletId = result.LotePalletId,
                MovimientoInventarioId = result.MovimientoInventarioId,
                CantidadRecibida = result.CantidadRecibida,
                CantidadPendiente = result.CantidadPendiente,
                EstadoEntrega = result.EstadoEntrega
            },
            "Recepción registrada correctamente."
        );
    }
    [HttpPatch("{id:int}/cancelar")]
    public async Task<IActionResult> CancelarEntregaProgramada(int id)
    {
        var result = await _entregaService.CancelarEntregaProgramadaAsync(id);

        if (!result.Success)
        {
            return result.ErrorType switch
            {
                ServiceErrorType.NotFound =>
                    ApiResponse.NotFound(result.ErrorMessage!),

                ServiceErrorType.Conflict =>
                    ApiResponse.Conflict(result.ErrorMessage!),

                _ => ApiResponse.ServerError()
            };
        }

        return ApiResponse.Ok(
            new { },
            "Entrega programada cancelada correctamente."
        );
    }
}