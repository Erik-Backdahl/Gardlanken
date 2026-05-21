using Backend.Services.IServices;
using Microsoft.AspNetCore.Mvc;

public static class ConvertUserMapping
{
    public static void ConfigureEndpoints(this WebApplication app)
    {
        app.MapDelete("/role", async ([FromQuery] string userGuid, IConvertUserService convertUserService) =>
        {
            try
            {
                await convertUserService.ConvertToUserAsync(userGuid);
            }
            catch (ArgumentException ex)
            {
                return Results.BadRequest($"{ex}");
            }
            catch (InvalidOperationException ex)
            {
                return Results.InternalServerError($"{ex}");
            }

            return Results.Ok();
        });

        app.MapDelete("/role/producer", async ([FromQuery] string userGuid, IConvertUserService convertUserService) =>
        {
            try
            {
                await convertUserService.ConvertUserToProducerAsync(userGuid);
            }
            catch (ArgumentException ex)
            {
                return Results.BadRequest($"{ex}");
            }
            catch (InvalidOperationException ex)
            {
                return Results.InternalServerError($"{ex}");
            }

            return Results.Ok();
        });
    }
}
