using Backend.Services.IServices;
using System.Security.Claims;

namespace Backend.EndpointMappings
{
    public class CheckoutMapping
    {
        public static void ConfigureEndpoints(WebApplication app)
        {
            app.MapGet("/checkout", async (HttpContext context, ICheckoutService checkoutService) =>
            {
                if (!context.User.Identity?.IsAuthenticated ?? true)
                {
                    return Results.Unauthorized();
                }
                var userGuid = context.User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
                if (userGuid == null)
                    return Results.BadRequest("No user Guid in claims");
                var checkout = await checkoutService.GetOrCreateAsync(userGuid);
                if (checkout != null)
                {
                    return Results.Ok(checkout);
                }
                return Results.NotFound();
            });
        }
    }
}
