using Maaker.Data;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Google;

public class AuthenticationMapping
{
    public static void ConfigureEndpoints(WebApplication app)
    {
        //EXAMPLE SYNTAX //EXAMPLE SYNTAX //EXAMPLE SYNTAX //EXAMPLE SYNTAX //EXAMPLE SYNTAX //EXAMPLE SYNTAX //EXAMPLE SYNTAX 
        app.MapGet("/Create-User", async (HttpContext httpContext, MaakerDbContext dbContext) =>
        {
            return await Authentication.CreateNewUser(httpContext, dbContext);
        });



        app.MapGet("/login", async (HttpContext context) =>
        {
            await context.ChallengeAsync(GoogleDefaults.AuthenticationScheme,
                new AuthenticationProperties { RedirectUri = "/" });
        });


    }
}
