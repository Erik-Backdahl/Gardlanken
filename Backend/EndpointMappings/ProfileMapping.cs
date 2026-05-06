using Backend.Repositories.IRepositories;
using Backend.Services;
using Backend.Services.IServices;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;

public static class ProfileMapping
{
    public static void ConfigureEndpoints(this WebApplication app)
    {
        app.MapGet("/user/{guid}", async (HttpContext context, string guid, IProfileService profileService) =>
        {
            try
            {
                var result = await profileService.GetPageInfo(guid);

                return Results.Ok(result);
            }
            catch (InvalidOperationException)
            {
                return Results.NotFound($"No user or producer found with guid: {guid}");
            }
        });
        app.MapGet("/check-user-is-admin", async (string userGuid, string rekoRingGuid, IRekoRingRepository rekoRingRepository) =>
        {
            var result = await rekoRingRepository.CheckUserIsAdminOfRekoRing(userGuid, rekoRingGuid);

            return Results.Ok(result);
        });

        app.MapPost("/follow", async (string originGuid, string targetGuid, IProfileService profileService) =>
        {
            await profileService.NewFollow(originGuid, targetGuid);
            return Results.Ok("Follow created successfully.");
        });

        app.MapDelete("/follow", async (string originGuid, string targetGuid, IProfileService profileService) =>
        {
            await profileService.DeleteFollow(originGuid, targetGuid);
            return Results.Ok("Follow deleted successfully.");
        });
        app.MapPost("/rekoring/join", async (string userGuid, string rekoRingGuid, IProfileService profileService) =>
        {
            await profileService.JoinRekoRing(userGuid, rekoRingGuid);
            return Results.Ok("Joined RekoRing successfully.");
        });

        app.MapDelete("/rekoring/leave", async (string userGuid, string rekoRingGuid, IProfileService profileService) =>
        {
            await profileService.LeaveRekoRing(userGuid, rekoRingGuid);
            return Results.Ok("Left RekoRing successfully.");
        });
    }
}