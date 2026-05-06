using Backend.Services;
using Backend.Services.IServices;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;

public static class FollowMapping
{
    public static void MapFollowEndpoints(this WebApplication app)
    {
        app.MapPost("/follow", async (string originGuid, string targetGuid, ITrackService trackService) =>
        {
            await trackService.NewFollow(originGuid, targetGuid);
            return Results.Ok("Follow created successfully.");
        });

        app.MapDelete("/follow", async (string originGuid, string targetGuid, ITrackService trackService) =>
        {
            await trackService.DeleteFollow(originGuid, targetGuid);
            return Results.Ok("Follow deleted successfully.");
        });
    }
}