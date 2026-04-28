using System.Data.Common;
using System.Security.Claims;
using Backend.DTOs;
using Backend.Repositories.IRepositories;
using Sprache;
using Microsoft.AspNetCore.Identity;

public class UserMapping
{
    public static void ConfigureEndpoints(WebApplication app)
    {
        app.MapGet("/me", async (HttpContext context, UserManager<ApplicationUser> userManager) =>
        {
            if (!context.User.Identity?.IsAuthenticated ?? true)
            {
                return Results.Unauthorized();
            }

            var userId = context.User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            var user = await userManager.FindByIdAsync(userId);

            if (user != null)
            {
                // User exists, return their data
                return Results.Ok();
            }

            return Results.NotFound();
        });
    }
}