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
                var checkout = await checkoutService.GetByUserGuidAsync(userGuid);
                if (checkout != null)
                {
                    return Results.Ok(checkout);
                }
                return Results.NotFound();
            });
        }
    }
}
