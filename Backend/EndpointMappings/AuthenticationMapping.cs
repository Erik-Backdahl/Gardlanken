using System.Security.Claims;
using Backend.DTOs;
using Backend.Repositories.IRepositories;
using Backend.Services.IServices;
using Backend.DTOs;
using Backend.Repositories.IRepositories;
using Backend.Services.IServices;
using Maaker.Data;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Google;
using Microsoft.EntityFrameworkCore;

public class AuthenticationMapping
{
    public static void ConfigureEndpoints(WebApplication app)
    {
        app.MapGet("/claims", async (HttpContext httpContext) =>
        {
            if (!httpContext.User.Identity?.IsAuthenticated ?? true)
            {
                return Results.Unauthorized();
            }
            var claims = httpContext.User.Claims
            .Select(c => new
            {
                Type = c.Type,
                Value = c.Value
            });

            return Results.Ok(claims);
        });
        app.MapGet("/claims", async (HttpContext httpContext) =>
        {
            if (!httpContext.User.Identity?.IsAuthenticated ?? true)
            {
                return Results.Unauthorized();
            }
            var claims = httpContext.User.Claims
            .Select(c => new
            {
                Type = c.Type,
                Value = c.Value
            });

            return Results.Ok(claims);
        });
        app.MapGet("/login", async (HttpContext context) =>
        {
            await context.ChallengeAsync(GoogleDefaults.AuthenticationScheme,
                new AuthenticationProperties { RedirectUri = "/me" });
        });

        app.MapPost("/create-user", async (CreateOrUpdateUserDTO userDetails, IUserService userService, HttpContext httpContext) =>
        {
            if (!httpContext.User.Identity?.IsAuthenticated ?? true)
                return Results.Unauthorized();

            try
            {
                var nameIdentifier = httpContext.User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
                if (nameIdentifier == null)
                    return Results.BadRequest("No userIdentifier in claims");
                var name = httpContext.User.FindFirst(ClaimTypes.Name)?.Value;

                if (name == null)
                    return Results.BadRequest("No name in claims");

                var email = httpContext.User.FindFirst(ClaimTypes.Email)?.Value;
                if (email == null)
                    return Results.BadRequest("No email in claims");


                var applicationUserDetails = new PrivateUserInfoDTO
                {
                    NameIdentifier = nameIdentifier,
                    Name = name,
                    Email = email,
                    Password = userDetails.password
                };
                userDetails.password = null;

                await userService.CreateDomainAndApplicationUserAsync(userDetails, applicationUserDetails);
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


        app.MapGet("/test-access", (HttpContext context) =>
        {
            if (!context.User.Identity?.IsAuthenticated ?? true)
                return Results.Unauthorized();

            var claims = context.User.Claims
                .Select(c => new { c.Type, c.Value });

            return Results.Ok(claims);
        });
    }
}
