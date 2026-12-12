
using AgroManager.DTOs.MovimientosReservaInventario;
using AgroManager.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace AgroManager.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class MovimientosReservaInventarioController(
    MovimientoReservaInventarioService movimientoService
) : ControllerBase
{
    [HttpGet]
    public async Task<IActionResult> ObtenerMovimientos(
        [FromQuery] MovimientoReservaInventarioFiltro filtro)
    {
        var movimientos = await movimientoService.ObtenerMovimientosAsync(filtro);

        return Ok(movimientos);
    }

    [HttpGet("{id:int}")]
    public async Task<IActionResult> ObtenerMovimientoPorId(int id)
    {
        var movimiento = await movimientoService.ObtenerMovimientoPorIdAsync(id);

        if (movimiento is null)
        {
            return NotFound(new
            {
                message = "No se encontró el movimiento de auditoría de reserva."
            });
        }

        return Ok(movimiento);
    }
}
