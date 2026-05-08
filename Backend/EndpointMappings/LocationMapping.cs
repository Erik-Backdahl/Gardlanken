using Backend.Repositories.IRepositories;
using Backend.Services.IServices;
using Microsoft.AspNetCore.Mvc;
using Sprache;

public static class LocationMapping
{
    public static void ConfigureEndpoints(WebApplication app)
    {
        app.MapGet("/find-nearby-reko", async (
            [FromQuery] string address,
            ILocationService locationService,
            GeocodingService geocodingService) =>
        {
            try
            {
                var coordinate = await geocodingService.GeocodeAsync(address);

                var result = await locationService.GetCloseRekoRingsFromCoordinateAsync(coordinate);
                return Results.Ok(result);
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.Message);
                return Results.NoContent();
            }
        });
        app.MapGet("/find-nearby-reko/coordinate", async ([FromQuery] Coordinate coordinate, ILocationService locationService) =>
        {
            if (coordinate is null)
                return Results.BadRequest("Invalid or missing coordinate. Expected format: lat,lng");

            try
            {
                var result = await locationService.GetCloseRekoRingsFromCoordinateAsync(coordinate);
                return Results.Ok(result);
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.Message);
                return Results.NoContent();
            }
        });
    }
}