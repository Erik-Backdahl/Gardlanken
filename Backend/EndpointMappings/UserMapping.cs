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
        app.MapGet("/profile/{guid}", async (HttpContext context, UserManager<ApplicationUser> userManager) =>
        {
            
        });
    }
}