
using AgroManager.DTOs;
using Microsoft.AspNetCore.Mvc;
using AgroManager.Helpers;
using Microsoft.AspNetCore.Authorization;
using AgroManager.Services;
using AgroManager.Enums;

namespace AgroManager.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class ProductsController(ProductService productService) : ControllerBase
{
    [HttpGet]
    public async Task<IActionResult> ListProducts()
    {
        var products = await productService.ObtenerProductosAsync();

        return Ok(products);
    }

    [HttpGet("{id}")]
    public async Task<IActionResult> GetProductID(int id)
    {
        var product = await productService.ObtenerProductoPorIdAsync(id);

        return product is null
            ? ApiResponse.NotFound("El producto no existe")
            : Ok(product);
    }

    [HttpPost]
    public async Task<IActionResult> CreateProduct(
        [FromBody] ProductRequest request)
    {
        var result = await productService.CrearProductoAsync(request);

        if (!result.Success)
        {
            return result.ErrorType switch
            {
                ServiceErrorType.NotFound =>
                    ApiResponse.NotFound(result.ErrorMessage!),

                _ => ApiResponse.ServerError("Error al crear el producto.")
            };
        }

        return ApiResponse.Created(
            new { Id = result.ProductoId },
            "Producto creado",
            $"/api/products/{result.ProductoId}");
    }

    [HttpPut("{id}")]
    public async Task<IActionResult> ActualizarProduct(
        [FromBody] ProductRequest request,
        int id)
    {
        var result = await productService.ActualizarProductoAsync(id, request);

        if (!result.Success)
        {
            return result.ErrorType switch
            {
                ServiceErrorType.NotFound =>
                    ApiResponse.NotFound(result.ErrorMessage!),

                ServiceErrorType.Conflict =>
                    ApiResponse.Conflict(result.ErrorMessage!),

                _ => ApiResponse.ServerError("Error al actualizar el producto.")
            };
        }

        return ApiResponse.Ok(
            new { Id = result.ProductoId },
            "Producto actualizado");
    }

    [HttpPatch("{id}/desactivar")]
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> DesactivarProducto(int id)
    {
        var result = await productService.DesactivarProductoAsync(id);

        if (!result.Success)
        {
            return result.ErrorType switch
            {
                ServiceErrorType.NotFound =>
                    ApiResponse.NotFound(result.ErrorMessage!),

                ServiceErrorType.Conflict =>
                    ApiResponse.Conflict(result.ErrorMessage!),

                _ => ApiResponse.ServerError("Error al desactivar el producto.")
            };
        }

        return ApiResponse.Ok(
            new { Id = id },
            "Producto desactivado");
    }

    [HttpPatch("{id}/activar")]
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> ActivarProducto(int id)
    {
        var result = await productService.ActivarProductoAsync(id);

        if (!result.Success)
        {
            return result.ErrorType switch
            {
                ServiceErrorType.NotFound =>
                    ApiResponse.NotFound(result.ErrorMessage!),

                ServiceErrorType.Conflict =>
                    ApiResponse.Conflict(result.ErrorMessage!),

                _ => ApiResponse.ServerError("Error al activar el producto.")
            };
        }

        return ApiResponse.Ok(
            new { Id = id },
            "Producto activado");
    }
}
