using AgroManager.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using AgroManager.DTOs.MovimientosInventario;

namespace AgroManager.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class MovimientosInventarioController(
    MovimientoInventarioService movimientoService
) : ControllerBase
{
    [HttpGet]
    public async Task<IActionResult> ObtenerMovimientos(
        [FromQuery] MovimientoInventarioFiltro filtro)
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
                message = "No se encontró el movimiento de inventario."
            });
        }

        return Ok(movimiento);
    }
}