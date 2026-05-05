using Backend.Services.IServices;

public class CheckoutMapping
{
    public static void ConfigureEndpoints(WebApplication app)
    {
        app.MapGet("/user/{guid}", async (HttpContext context, string guid, IProfileService profileService) =>
        {//FLYTTA DENNA NÄR VI MERGAT BRANSHER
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
    }
}