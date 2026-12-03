using AgroManager.Data;
using AgroManager.DTOs;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace AgroManager.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class LotesController(AppDbContext db) : ControllerBase
{
    [HttpGet]
    public async Task<IActionResult> ListarLotes()
    {
        var lotes = await db.LotePallets
            .Include(l => l.Product)
            .AsNoTracking()
            .ToListAsync();

        var response = lotes
            .Select(l => new LotePalletResponse(l))
            .ToList();

        return Ok(response);
    }
    [HttpGet("{id:int}")]
    public async Task<IActionResult> ObtenerLote(int id)
    {
        var lote = await db.LotePallets
            .Include(l => l.Product)
            .AsNoTracking()
            .FirstOrDefaultAsync(l => l.Id == id);

        if (lote is null)
        {
            return NotFound(new
            {
                message = "El lote no existe."
            });
        }

        var response = new LotePalletResponse(lote);

        return Ok(response);
    }
    [HttpGet("producto/{productoId:int}")]
    public async Task<IActionResult> ListarLotesPorProducto(int productoId)
    {
        var productoExists = await db.Products
            .AnyAsync(p => p.Id == productoId);

        if (!productoExists)
        {
            return NotFound(new
            {
                message = "El producto no existe."
            });
        }

        var lotes = await db.LotePallets
            .Where(l => l.ProductId == productoId)
            .Include(l => l.Product)
            .AsNoTracking()
            .ToListAsync();

        var response = lotes
            .Select(l => new LotePalletResponse(l))
            .ToList();

        return Ok(response);
    }
}