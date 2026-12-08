
using AgroManager.Data;
using AgroManager.DTOs.MovimientosInventario;
using Microsoft.EntityFrameworkCore;


namespace AgroManager.Services;

public class MovimientoInventarioService
{
    private readonly AppDbContext _db;

    public MovimientoInventarioService(AppDbContext db)
    {
        _db = db;
    }

    public async Task<MovimientoInventarioPaginadoResponse>
        ObtenerMovimientosAsync(MovimientoInventarioFiltro filtro)
    {
        if (filtro.Pagina < 1)
        {
            filtro.Pagina = 1;
        }

        if (filtro.TamanioPagina < 1)
        {
            filtro.TamanioPagina = 10;
        }

        if (filtro.TamanioPagina > 100)
        {
            filtro.TamanioPagina = 100;
        }
        var query = _db.MovimientoInventarios
            .Include(m => m.Product)
            .Include(m => m.LotePallet)
            .Include(m => m.User)
            .AsNoTracking()
            .AsQueryable();

        if (filtro.ProductoId.HasValue)
        {
            query = query.Where(m => m.ProductoId == filtro.ProductoId.Value);
        }

        if (filtro.Tipo.HasValue)
        {
            query = query.Where(m => m.Tipo == filtro.Tipo.Value);
        }

        if (filtro.FechaDesde.HasValue)
        {
            query = query.Where(m => m.Fecha >= filtro.FechaDesde.Value);
        }

        if (filtro.FechaHasta.HasValue)
        {
            var fechaHastaExclusiva = filtro.FechaHasta.Value.Date.AddDays(1);

            query = query.Where(m => m.Fecha < fechaHastaExclusiva);
        }

        // Cantidad total de registros que cumplen los filtros.
        var totalRegistros = await query.CountAsync();

        // Calculamos la cantidad de páginas.
        var totalPaginas = (int)Math.Ceiling(
            totalRegistros / (double)filtro.TamanioPagina
        );

        // Calculamos desde qué registro comenzar.
        var saltar = (filtro.Pagina - 1) * filtro.TamanioPagina;

        // Obtenemos solamente los movimientos de la página solicitada.
        var movimientos = await query
            .OrderByDescending(m => m.Fecha)
            .ThenByDescending(m => m.Id)
            .Skip(saltar)
            .Take(filtro.TamanioPagina)
            .ToListAsync();

        // Construimos la respuesta.
        return new MovimientoInventarioPaginadoResponse
        {
            Pagina = filtro.Pagina,
            TamanioPagina = filtro.TamanioPagina,
            TotalRegistros = totalRegistros,
            TotalPaginas = totalPaginas,
            Movimientos = movimientos
                .Select(m => new MovimientoInventarioResponse(m))
                .ToList()
        };
    }
    public async Task<MovimientoInventarioResponse?> ObtenerMovimientoPorIdAsync(int id)
    {
        var movimiento = await _db.MovimientoInventarios
            .Include(m => m.Product)
            .Include(m => m.LotePallet)
            .Include(m => m.User)
            .AsNoTracking()
            .FirstOrDefaultAsync(m => m.Id == id);

        if (movimiento is null)
        {
            return null;
        }

        return new MovimientoInventarioResponse(movimiento);
    }
}
