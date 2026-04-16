using System.Data.Common;
using System.Security.Claims;
using Backend.DTOs;
using Backend.Repositories.IRepositories;
using Sprache;

public class UserMapping
{
    public static void ConfigureEndpoints(WebApplication app)
    {
        app.MapPost("/create-user", async (CreateOrUpdateUserDTO UserInfo, IUserService userService, HttpContext httpContext) =>
        {
            if (!httpContext.User.Identity?.IsAuthenticated ?? true)
            {
                return Results.Unauthorized();
            }

            var subjectId = httpContext.User.FindFirst(ClaimTypes.NameIdentifier)?.Value;

            if (string.IsNullOrEmpty(subjectId))
                return Results.BadRequest("Subject ID not found in claims.");
                
            try
            {
                await userService.CreateUser(UserInfo, subjectId);
                return Results.Created();
            }
            catch (InvalidOperationException ex)
            {
                return Results.Conflict(ex.Message);
            }
            catch (Exception ex)
            {
                return Results.Problem(ex.Message);
            }
        });
        app.MapGet("/public-user-info", async (HttpContext context, IUserService userService) =>
        {

        });
    }
}