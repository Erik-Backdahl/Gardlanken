using Backend.Models;
using Backend.Services.IServices;
using Microsoft.AspNetCore.Mvc;

public static class RekoRingMapping
{
    public static void ConfigureEndpoints(WebApplication app)
    {
        app.MapGet("/rekorings", async(
            [FromServices] IRekoRingService rekoRingService) =>
        {
            var result = await rekoRingService.GetAllAsync();

            return Results.Ok(result);
        });

        app.MapGet("/rekorings/{id}", async (
            string id,
            [FromServices] IRekoRingService rekoRingService) =>
        {
            var result = await rekoRingService.GetByIdAsync(id);

            return result is not null
                ? Results.Ok(result)
                : Results.NotFound();
        });

        app.MapPost("/rekorings", async (
            RekoRing rekoRing,
            [FromServices] IRekoRingService rekoRingService) =>
        {
            var created = await rekoRingService.CreateAsync(rekoRing);

            return Results.Created(
                $"/rekorings/{created.PlaceOfBusinessGuid}",
                created);
        });

        app.MapDelete("/rekorings/{id}", async (
            string id,
            [FromServices] IRekoRingService rekoRingService) =>
        {
            var deleted = await rekoRingService.DeleteAsync(id);

            return deleted
                ? Results.NoContent()
                : Results.NotFound();
        });

        app.MapPost("/rekorings/{id}/join", async (
            string id,
            string userGuid,
            [FromServices] IRekoRingService rekoRingService) =>
        {
            await rekoRingService.JoinRekoRing(userGuid, id);

            return Results.Ok();
        });

        app.MapPost("/rekorings/{id}/leave", async (
            string id,
            string userGuid,
            [FromServices] IRekoRingService rekoRingService) =>
        {
            await rekoRingService.LeaveRekoRing(userGuid, id);

            return Results.Ok();
        });

        app.MapGet("/rekorings/{id}/is-admin/{userGuid}", async (
            string id,
            string userGuid,
            [FromServices] IRekoRingService rekoRingService) =>
        {
            var result = await rekoRingService
                .CheckUserIsAdminOfRekoRing(userGuid, id);

            return Results.Ok(result);
        });
    }
}
