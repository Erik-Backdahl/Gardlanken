using Maaker.Data;

public class AuthenticationMapping
{
    public static void ConfigureEndpoints(WebApplication app)
    {
        //EXAMPLE SYNTAX //EXAMPLE SYNTAX //EXAMPLE SYNTAX //EXAMPLE SYNTAX //EXAMPLE SYNTAX //EXAMPLE SYNTAX //EXAMPLE SYNTAX 
        app.MapGet("/Create-User", async (HttpContext httpContext, MaakerDbContext dbContext) =>
        {
            return await Authentication.CreateNewUser(httpContext, dbContext);
        });
    }
}