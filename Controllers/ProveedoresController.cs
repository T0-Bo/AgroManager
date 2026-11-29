using AgroManager.DTOs.Proveedores;
using AgroManager.Enums;
using AgroManager.Helpers;
using AgroManager.Services;
using AgroManager.Services.Results;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace AgroManager.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class ProveedoresController : ControllerBase
{
    private readonly ProveedorService _proveedorService;

    public ProveedoresController(ProveedorService proveedorService)
    {
        _proveedorService = proveedorService;
    }

    [HttpGet]
    public async Task<IActionResult> ObtenerProveedores()
    {
        List<ProveedorResponse> proveedores =
            await _proveedorService.ObtenerProveedoresAsync();

        return ApiResponse.Ok(
            proveedores,
            "Proveedores obtenidos correctamente.");
    }

    [HttpGet("{id:int}")]
    public async Task<IActionResult> ObtenerProveedorPorId(int id)
    {
        ProveedorResponse? proveedor =
            await _proveedorService.ObtenerProveedorPorIdAsync(id);

        if (proveedor is null)
        {
            return ApiResponse.NotFound(
                "No se encontró el proveedor indicado.");
        }

        return ApiResponse.Ok(
            proveedor,
            "Proveedor obtenido correctamente.");
    }

    [HttpPost]
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> CrearProveedor(
        [FromBody] CrearProveedorRequest request)
    {
        CrearProveedorResult result =
            await _proveedorService.CrearProveedorAsync(request);

        if (!result.Success)
        {
            return result.ErrorType switch
            {
                ServiceErrorType.Conflict =>
                    ApiResponse.Conflict(result.ErrorMessage!),

                ServiceErrorType.Validation =>
                    ApiResponse.BadRequest(result.ErrorMessage!),

                _ => ApiResponse.ServerError()
            };
        }

        return ApiResponse.Created(
            new { ProveedorId = result.ProveedorId },
            "Proveedor creado correctamente.");
    }

    [HttpPut("{id:int}")]
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> ActualizarProveedor(
        int id,
        [FromBody] ActualizarProveedorRequest request)
    {
        CrearProveedorResult result =
            await _proveedorService.ActualizarProveedorAsync(id, request);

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

        return ApiResponse.Ok(
            new { ProveedorId = result.ProveedorId },
            "Proveedor actualizado correctamente.");
    }

    [HttpPatch("{id:int}/desactivar")]
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> DesactivarProveedor(int id)
    {
        ProveedorEstadoResult result =
            await _proveedorService.DesactivarProveedorAsync(id);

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
            new{ },
            "Proveedor desactivado correctamente.");
    }

    [HttpPatch("{id:int}/activar")]
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> ActivarProveedor(int id)
    {
        ProveedorEstadoResult result =
            await _proveedorService.ActivarProveedorAsync(id);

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
            new{ },
            "Proveedor activado correctamente.");
    }
}