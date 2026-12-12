
using AgroManager.Data;
using AgroManager.DTOs.ReservasInventario;
using Microsoft.EntityFrameworkCore;

namespace AgroManager.Services;

public class ReservaInventarioService
{
    private readonly AppDbContext _db;

    public ReservaInventarioService(AppDbContext db)
    {
        _db = db;
    }

    public async Task<ReservaInventarioPaginadoResponse> ObtenerReservasAsync(
        ReservaInventarioFiltro filtro)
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

        var query = _db.ReservasInventario
            .Include(r => r.PedidoDetalle)
                .ThenInclude(pd => pd.Product)
            .Include(r => r.LotePallet)
            .AsNoTracking()
            .AsQueryable();

        if (filtro.PedidoId.HasValue)
        {
            query = query.Where(r =>
                r.PedidoDetalle.PedidoId == filtro.PedidoId.Value);
        }

        if (filtro.PedidoDetalleId.HasValue)
        {
            query = query.Where(r =>
                r.PedidoDetalleId == filtro.PedidoDetalleId.Value);
        }

        if (filtro.ProductoId.HasValue)
        {
            query = query.Where(r =>
                r.PedidoDetalle.ProductId == filtro.ProductoId.Value);
        }

        if (filtro.LotePalletId.HasValue)
        {
            query = query.Where(r =>
                r.LotePalletId == filtro.LotePalletId.Value);
        }

        var totalRegistros = await query.CountAsync();

        var totalPaginas = (int)Math.Ceiling(
            totalRegistros / (double)filtro.TamanioPagina
        );

        var saltar = (filtro.Pagina - 1) * filtro.TamanioPagina;

        var reservas = await query
            .OrderByDescending(r => r.Id)
            .Skip(saltar)
            .Take(filtro.TamanioPagina)
            .ToListAsync();

        return new ReservaInventarioPaginadoResponse
        {
            Pagina = filtro.Pagina,
            TamanioPagina = filtro.TamanioPagina,
            TotalRegistros = totalRegistros,
            TotalPaginas = totalPaginas,
            Reservas = reservas
                .Select(r => new ReservaInventarioResponse(r))
                .ToList()
        };
    }

    public async Task<ReservaInventarioResponse?> ObtenerReservaPorIdAsync(int id)
    {
        var reserva = await _db.ReservasInventario
            .Include(r => r.PedidoDetalle)
                .ThenInclude(pd => pd.Product)
            .Include(r => r.LotePallet)
            .AsNoTracking()
            .FirstOrDefaultAsync(r => r.Id == id);

        if (reserva is null)
        {
            return null;
        }

        return new ReservaInventarioResponse(reserva);
    }
}
