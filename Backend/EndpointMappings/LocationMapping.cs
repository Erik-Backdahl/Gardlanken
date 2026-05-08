using Backend.Repositories.IRepositories;
using Backend.Services.IServices;
using Microsoft.AspNetCore.Mvc;
using Sprache;

public static class LocationMapping
{
    public static void ConfigureEndpoints(WebApplication app)
    {
        app.MapGet("/find-nearby", async (
            [FromQuery] string city,
            ILocationService locationService,
            GeocodingService geocodingService) =>
        {
            try
            {
                var coordinate = await geocodingService.GeocodeAsync(city);

                var result = await locationService.GetCloseRekoRingsFromCoordinateAsync(coordinate);
                return Results.Ok(result);
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.Message);
                return Results.NoContent();
            }
        });
        app.MapGet("/find-nearby/coordinate", async ([FromBody] Coordinate coordinate, ILocationService locationService) =>
        {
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