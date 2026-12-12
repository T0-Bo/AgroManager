
using AgroManager.DTOs.ReservasInventario;
using AgroManager.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace AgroManager.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class ReservasInventarioController(
    ReservaInventarioService reservaService
) : ControllerBase
{
    [HttpGet]
    public async Task<IActionResult> ObtenerReservas(
        [FromQuery] ReservaInventarioFiltro filtro)
    {
        var reservas = await reservaService.ObtenerReservasAsync(filtro);

        return Ok(reservas);
    }

    [HttpGet("{id:int}")]
    public async Task<IActionResult> ObtenerReservaPorId(int id)
    {
        var reserva = await reservaService.ObtenerReservaPorIdAsync(id);

        if (reserva is null)
        {
            return NotFound(new
            {
                message = "No se encontró la reserva de inventario."
            });
        }

        return Ok(reserva);
    }
}
