using AgroManager.Enums;
using AgroManager.Models;
using AgroManager.Services.Results;
using AgroManager.Data;
using AgroManager.DTOs;
using Microsoft.EntityFrameworkCore;

namespace AgroManager.Services;

public class ProductService
{
    private readonly AppDbContext _context;

    public ProductService(AppDbContext context)
    {
        _context = context;
    }

    public async Task<List<ProductoResponse>> ObtenerProductosAsync()
    {
        return await _context.Products
            .Where(p => p.IsActive)
            .OrderBy(p => p.Name)
            .Select(p => new ProductoResponse(p)
            {
                MarcaName = p.Marca != null ? p.Marca.Name : null,
                CategoryName = p.Category.Name,
                Stock = p.LotePallets.Sum(lp => lp.CantidadActual)
            })
            .AsNoTracking()
            .ToListAsync();
    }

    public async Task<ProductoResponse?> ObtenerProductoPorIdAsync(int id)
    {
        return await _context.Products
            .Where(p => p.Id == id)
            .Select(p => new ProductoResponse(p)
            {
                MarcaName = p.Marca != null ? p.Marca.Name : null,
                CategoryName = p.Category.Name,
                Stock = p.LotePallets.Sum(lp => lp.CantidadActual)
            })
            .AsNoTracking()
            .FirstOrDefaultAsync();
    }

    public async Task<CrearProductoResult> CrearProductoAsync(
    ProductRequest request)
    {
        bool existeCategoria = await _context.Categories
            .AnyAsync(c => c.Id == request.CategoryId);

        if (!existeCategoria)
        {
            return CrearProductoResult.Fail(
                "La categoría no existe.",
                ServiceErrorType.NotFound);
        }

        if (request.MarcaId.HasValue)
        {
            bool existeMarca = await _context.Marcas
                .AnyAsync(m => m.Id == request.MarcaId);

            if (!existeMarca)
            {
                return CrearProductoResult.Fail(
                    "La marca no existe.",
                    ServiceErrorType.NotFound);
            }
        }

        var producto = new Product
        {
            Name = request.Name!.Trim(),
            Description = request.Description?.Trim(),
            Price = request.Price!.Value,
            Unit = request.Unit!.Value,
            CategoryId = request.CategoryId!.Value,
            MarcaId = request.MarcaId
        };

        _context.Products.Add(producto);

        await _context.SaveChangesAsync();

        return CrearProductoResult.Ok(producto.Id);
    }
    public async Task<CrearProductoResult> ActualizarProductoAsync(
    int id,
    ProductRequest request)
    {
        var producto = await _context.Products
            .FirstOrDefaultAsync(p => p.Id == id);

        if (producto is null)
        {
            return CrearProductoResult.Fail(
                "El producto no existe.",
                ServiceErrorType.NotFound);
        }

        if (!producto.IsActive)
        {
            return CrearProductoResult.Fail(
                "No se puede actualizar un producto desactivado.",
                ServiceErrorType.Conflict);
        }

        bool existeCategoria = await _context.Categories
            .AnyAsync(c => c.Id == request.CategoryId);

        if (!existeCategoria)
        {
            return CrearProductoResult.Fail(
                "La categoría no existe.",
                ServiceErrorType.NotFound);
        }

        if (request.MarcaId.HasValue)
        {
            bool existeMarca = await _context.Marcas
                .AnyAsync(m => m.Id == request.MarcaId);

            if (!existeMarca)
            {
                return CrearProductoResult.Fail(
                    "La marca no existe.",
                    ServiceErrorType.NotFound);
            }
        }

        producto.Name = request.Name!.Trim();
        producto.Description = request.Description?.Trim();
        producto.Price = request.Price!.Value;
        producto.Unit = request.Unit!.Value;
        producto.CategoryId = request.CategoryId!.Value;
        producto.MarcaId = request.MarcaId;

        await _context.SaveChangesAsync();

        return CrearProductoResult.Ok(producto.Id);
    }
    public async Task<ProductoEstadoResult> DesactivarProductoAsync(int id)
    {
        var producto = await _context.Products
            .FirstOrDefaultAsync(p => p.Id == id);

        if (producto is null)
        {
            return ProductoEstadoResult.Fail(
                "El producto no existe.",
                ServiceErrorType.NotFound);
        }

        if (!producto.IsActive)
        {
            return ProductoEstadoResult.Fail(
                "El producto ya se encuentra desactivado.",
                ServiceErrorType.Conflict);
        }

        producto.IsActive = false;

        await _context.SaveChangesAsync();

        return ProductoEstadoResult.Ok();
    }
    public async Task<ProductoEstadoResult> ActivarProductoAsync(int id)
    {
        var producto = await _context.Products
            .FirstOrDefaultAsync(p => p.Id == id);

        if (producto is null)
        {
            return ProductoEstadoResult.Fail(
                "El producto no existe.",
                ServiceErrorType.NotFound);
        }

        if (producto.IsActive)
        {
            return ProductoEstadoResult.Fail(
                "El producto ya se encuentra activo.",
                ServiceErrorType.Conflict);
        }

        producto.IsActive = true;

        await _context.SaveChangesAsync();

        return ProductoEstadoResult.Ok();
    }
}
