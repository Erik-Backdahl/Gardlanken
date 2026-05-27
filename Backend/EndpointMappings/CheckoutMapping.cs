using Backend.Services.IServices;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace Backend.EndpointMappings
{
    public class CheckoutMapping
    {
        public static void ConfigureEndpoints(WebApplication app)
        {
            app.MapGet("/checkout", async (HttpContext context, ICheckoutService checkoutService) =>
            {
                var userGuid = GetUserGuid(context);
                if (userGuid == null) return Results.Unauthorized();

                var checkout = await checkoutService.GetOrCreateCheckoutAsync(userGuid);
                return Results.Ok(checkout);
            });//.RequireAuthorization();

            app.MapPost("/checkout/items", async (HttpContext context, ICheckoutService checkoutService, string productGuid, int quantity) =>
            {
                var userGuid = GetUserGuid(context);
                if (userGuid == null) return Results.Unauthorized();

                try
                {
                    var item = await checkoutService.AddProductAsync(userGuid, productGuid, quantity);
                    return Results.Ok(item);
                }
                catch (ArgumentException e) { return Results.BadRequest(e.Message); }
                catch (KeyNotFoundException e) { return Results.NotFound(e.Message); }
                catch (InvalidOperationException e) { return Results.Conflict(e.Message); }
            }).RequireAuthorization();

            app.MapDelete("/checkout/items", async (HttpContext context, ICheckoutService checkoutService, string productGuid) =>
            {
                var userGuid = GetUserGuid(context);
                if (userGuid == null) return Results.Unauthorized();

                try
                {
                    await checkoutService.RemoveProductAsync(userGuid, productGuid);
                    return Results.NoContent(); //används istället för Ok vid borttagning
                }
                catch (ArgumentException e) { return Results.BadRequest(e.Message); }
                catch (KeyNotFoundException e) { return Results.NotFound(e.Message); }
            }).RequireAuthorization();

            app.MapDelete("/checkout", async (HttpContext context, ICheckoutService checkoutService) =>
            {
                var userGuid = GetUserGuid(context);
                if (userGuid == null) return Results.Unauthorized();

                try
                {
                    await checkoutService.ClearAsync(userGuid);
                    return Results.NoContent();
                }
                catch (ArgumentException e) { return Results.BadRequest(e.Message); }
                catch (KeyNotFoundException e) { return Results.NotFound(e.Message); }
            }).RequireAuthorization();
        }
        //hjälpmetod för att få ut userGuid från claims, används i flera endpoints
        private static string? GetUserGuid(HttpContext context)
        {
            if (!context.User.Identity?.IsAuthenticated ?? true) return null;
            return context.User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
        }
    }
}
