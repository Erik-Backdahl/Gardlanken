using Maaker.Data;

public class MessagingMapping
{
    public static void ConfigureEndpoints(WebApplication app)
    {
        //EXAMPLE SYNTAX //EXAMPLE SYNTAX //EXAMPLE SYNTAX //EXAMPLE SYNTAX //EXAMPLE SYNTAX //EXAMPLE SYNTAX //EXAMPLE SYNTAX 
        app.MapGet("/send-message", async (HttpContext httpContext, MaakerDbContext dbContext) =>
        {

        });
    }
}
