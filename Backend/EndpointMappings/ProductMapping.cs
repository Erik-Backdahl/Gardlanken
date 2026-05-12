using Backend.DTOs;
using Backend.Services.IServices;
using Microsoft.AspNetCore.Mvc;

public class ProductMapping
{
    public static void ConfigureEndpoints(WebApplication app)
    {
        app.MapPost("/products", async (CreateOrUpdateProductDTO dto, IProductService productService) =>
        {
            await productService.CreateProductAsync(dto);
            return Results.Created($"/products/{dto.Title}", dto);
        });

        app.MapPut("/products/{productGuid}", async (string productGuid, CreateOrUpdateProductDTO dto, IProductService productService) =>
        {
            await productService.UpdateProductAsync(productGuid, dto);
            return Results.Ok();
        });

        app.MapGet("/products/{productGuid}", async (string productGuid, IProductService productService) =>
        {
            var product = await productService.GetSingleProductAsync(productGuid);
            return product is not null ? Results.Ok(product) : Results.NotFound();
        });

        app.MapPost("/products/filter", async (
            [FromBody] ProductFilterDTO filter,
            IProductService productService) =>
        {
            
            var products = await productService.GetFilteredProductsAsync(filter);
            return Results.Ok(products);
        });

        app.MapDelete("/products/{productGuid}", async (string productGuid, string userGuid, IProductService productService) =>
        {
            var result = await productService.DeleteProductAsync(userGuid, productGuid);
            return result ? Results.NoContent() : Results.NotFound();
        });
        app.MapGet("/products/categories", async (IProductService productService) =>
        {
            var result = await productService.GetAllCategoriesAsync();
            return Results.Ok(result);
        });
    }
}