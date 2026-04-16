using System.Security.Claims;
using Maaker.Data;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Google;
using Microsoft.EntityFrameworkCore;

public class AuthenticationMapping
{
    public static void ConfigureEndpoints(WebApplication app)
    {
        //EXAMPLE SYNTAX //EXAMPLE SYNTAX //EXAMPLE SYNTAX //EXAMPLE SYNTAX //EXAMPLE SYNTAX //EXAMPLE SYNTAX //EXAMPLE SYNTAX 
        app.MapGet("/Create-User", async (HttpContext httpContext, MaakerDbContext dbContext) =>
        {
            
        });

        app.MapGet("/login", async (HttpContext context) =>
        {
            await context.ChallengeAsync(GoogleDefaults.AuthenticationScheme,
                new AuthenticationProperties { RedirectUri = "/" });


        });

        app.MapGet("/testAccess", (HttpContext context) =>
        {
            if (!context.User.Identity?.IsAuthenticated ?? true)
                return Results.Unauthorized();

            var userId = context.User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            var email = context.User.FindFirst(ClaimTypes.Email)?.Value;
            var name = context.User.FindFirst(ClaimTypes.Name)?.Value;

            return Results.Ok(new
            {
                userId,
                email,
                name
            });
        });

    }
}
