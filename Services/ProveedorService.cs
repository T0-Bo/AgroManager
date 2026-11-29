using AgroManager.Data;
using AgroManager.DTOs.Proveedores;
using AgroManager.Enums;
using AgroManager.Models;
using AgroManager.Services.Results;
using Microsoft.EntityFrameworkCore;

namespace AgroManager.Services;

public class ProveedorService
{
    private readonly AppDbContext _context;

    public ProveedorService(AppDbContext context)
    {
        _context = context;
    }

    public async Task<CrearProveedorResult> CrearProveedorAsync(
        CrearProveedorRequest request)
    {
        string documento = request.Documento.Trim();

        bool documentoExiste = await _context.Proveedores
            .AnyAsync(p => p.Documento == documento);

        if (documentoExiste)
        {
            return CrearProveedorResult.Fail(
                "Ya existe un proveedor con ese documento.",
                ServiceErrorType.Conflict);
        }

        var proveedor = new Proveedor
        {
            Name = request.Name.Trim(),
            Documento = documento,
            Telefono = request.Telefono.Trim(),
            Email = request.Email?.Trim(),
            Direccion = request.Direccion?.Trim()
        };

        _context.Proveedores.Add(proveedor);

        await _context.SaveChangesAsync();

        return CrearProveedorResult.Ok(proveedor.Id);
    }

    public async Task<List<ProveedorResponse>> ObtenerProveedoresAsync()
    {
        return await _context.Proveedores
            .OrderBy(p => p.Name)
            .Select(p => new ProveedorResponse
            {
                Id = p.Id,
                Name = p.Name,
                Documento = p.Documento,
                Telefono = p.Telefono,
                Email = p.Email,
                Direccion = p.Direccion,
                Activo = p.Activo
            })
            .ToListAsync();
    }

    public async Task<ProveedorResponse?> ObtenerProveedorPorIdAsync(int id)
    {
        return await _context.Proveedores
            .Where(p => p.Id == id)
            .Select(p => new ProveedorResponse
            {
                Id = p.Id,
                Name = p.Name,
                Documento = p.Documento,
                Telefono = p.Telefono,
                Email = p.Email,
                Direccion = p.Direccion,
                Activo = p.Activo
            })
            .FirstOrDefaultAsync();
    }

    public async Task<CrearProveedorResult> ActualizarProveedorAsync(
    int id,
    ActualizarProveedorRequest request)
    {
        var proveedor = await _context.Proveedores
            .FirstOrDefaultAsync(p => p.Id == id);

        if (proveedor is null)
        {
            return CrearProveedorResult.Fail(
                "No se encontró el proveedor indicado.",
                ServiceErrorType.NotFound);
        }

        string documento = request.Documento.Trim();

        bool documentoExiste = await _context.Proveedores
            .AnyAsync(p => p.Id != id && p.Documento == documento);

        if (documentoExiste)
        {
            return CrearProveedorResult.Fail(
                "El documento indicado ya pertenece a otro proveedor.",
                ServiceErrorType.Conflict);
        }

        proveedor.Name = request.Name.Trim();
        proveedor.Documento = documento;
        proveedor.Telefono = request.Telefono.Trim();
        proveedor.Email = request.Email?.Trim();
        proveedor.Direccion = request.Direccion?.Trim();

        await _context.SaveChangesAsync();

        return CrearProveedorResult.Ok(proveedor.Id);
    }

    public async Task<ProveedorEstadoResult> DesactivarProveedorAsync(int id)
    {
        var proveedor = await _context.Proveedores
            .FirstOrDefaultAsync(p => p.Id == id);

        if (proveedor is null)
        {
            return ProveedorEstadoResult.Fail(
                "No se encontró el proveedor indicado.",
                ServiceErrorType.NotFound);
        }

        if (!proveedor.Activo)
        {
            return ProveedorEstadoResult.Fail(
                "El proveedor ya se encuentra desactivado.",
                ServiceErrorType.Conflict);
        }

        proveedor.Activo = false;

        await _context.SaveChangesAsync();

        return ProveedorEstadoResult.Ok();
    }
    public async Task<ProveedorEstadoResult> ActivarProveedorAsync(int id)
    {
        var proveedor = await _context.Proveedores
            .FirstOrDefaultAsync(p => p.Id == id);

        if (proveedor is null)
        {
            return ProveedorEstadoResult.Fail(
                "No se encontró el proveedor indicado.",
                ServiceErrorType.NotFound);
        }

        if (proveedor.Activo)
        {
            return ProveedorEstadoResult.Fail(
                "El proveedor ya se encuentra activo.",
                ServiceErrorType.Conflict);
        }

        proveedor.Activo = true;

        await _context.SaveChangesAsync();

        return ProveedorEstadoResult.Ok();
    }
}