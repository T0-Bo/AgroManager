
using AgroManager.Data;
using AgroManager.DTOs.MovimientosReservaInventario;
using Microsoft.EntityFrameworkCore;

namespace AgroManager.Services;

public class MovimientoReservaInventarioService
{
    private readonly AppDbContext _db;

    public MovimientoReservaInventarioService(AppDbContext db)
    {
        _db = db;
    }

    public async Task<MovimientoReservaInventarioPaginadoResponse>
        ObtenerMovimientosAsync(MovimientoReservaInventarioFiltro filtro)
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

        var query = _db.MovimientosReservaInventario
            .Include(m => m.ReservaInventario)
                .ThenInclude(r => r.PedidoDetalle)
                    .ThenInclude(pd => pd.Product)
            .Include(m => m.ReservaInventario)
                .ThenInclude(r => r.LotePallet)
            .Include(m => m.User)
            .AsNoTracking()
            .AsQueryable();

        if (filtro.ReservaInventarioId.HasValue)
        {
            query = query.Where(m =>
                m.ReservaInventarioId == filtro.ReservaInventarioId.Value);
        }
        if (filtro.PedidoId.HasValue)
        {
            query = query.Where(m =>
                m.ReservaInventario.PedidoDetalle.PedidoId == filtro.PedidoId.Value);
        }

        if (filtro.UserId.HasValue)
        {
            query = query.Where(m =>
                m.UserId == filtro.UserId.Value);
        }

        if (filtro.TipoMovimiento.HasValue)
        {
            query = query.Where(m =>
                m.TipoMovimiento == filtro.TipoMovimiento.Value);
        }

        if (filtro.FechaDesde.HasValue)
        {
            query = query.Where(m =>
                m.Fecha >= filtro.FechaDesde.Value);
        }

        if (filtro.FechaHasta.HasValue)
        {
            var fechaHastaExclusiva = filtro.FechaHasta.Value.Date.AddDays(1);

            query = query.Where(m =>
                m.Fecha < fechaHastaExclusiva);
        }

        var totalRegistros = await query.CountAsync();

        var totalPaginas = (int)Math.Ceiling(
            totalRegistros / (double)filtro.TamanioPagina
        );

        var saltar = (filtro.Pagina - 1) * filtro.TamanioPagina;

        var movimientos = await query
            .OrderByDescending(m => m.Fecha)
            .ThenByDescending(m => m.Id)
            .Skip(saltar)
            .Take(filtro.TamanioPagina)
            .ToListAsync();

        return new MovimientoReservaInventarioPaginadoResponse
        {
            Pagina = filtro.Pagina,
            TamanioPagina = filtro.TamanioPagina,
            TotalRegistros = totalRegistros,
            TotalPaginas = totalPaginas,
            Movimientos = movimientos
                .Select(m => new MovimientoReservaInventarioResponse(m))
                .ToList()
        };
    }

    public async Task<MovimientoReservaInventarioResponse?>
        ObtenerMovimientoPorIdAsync(int id)
    {
        var movimiento = await _db.MovimientosReservaInventario
            .Include(m => m.ReservaInventario)
                .ThenInclude(r => r.PedidoDetalle)
                    .ThenInclude(pd => pd.Product)
            .Include(m => m.ReservaInventario)
                .ThenInclude(r => r.LotePallet)
            .Include(m => m.User)
            .AsNoTracking()
            .FirstOrDefaultAsync(m => m.Id == id);

        if (movimiento is null)
        {
            return null;
        }

        return new MovimientoReservaInventarioResponse(movimiento);
    }
}
