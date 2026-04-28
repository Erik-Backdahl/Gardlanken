        using System.Security.Claims;
        using Backend.DTOs;
        using Backend.Services.IServices;
        using Microsoft.AspNetCore.Authentication;
        using Microsoft.AspNetCore.Authentication.Google;
        using Microsoft.AspNetCore.Identity;
        using Microsoft.AspNetCore.Identity.Data;

        public class AuthenticationMapping
        {
            public static void ConfigureEndpoints(WebApplication app)
            {
                app.MapPost("/login", async (
                    HttpContext httpContext,
                    UserManager<ApplicationUser> userManager,
                    SignInManager<ApplicationUser> signInManager,
                    ITokenService tokenService) =>
                {
                    var form = await httpContext.Request.ReadFromJsonAsync<LoginRequest>();
                    if (form == null) return Results.BadRequest("Invalid request");

                    var user = await userManager.FindByEmailAsync(form.Email);
                    if (user == null) return Results.Unauthorized();

                    var result = await signInManager.CheckPasswordSignInAsync(
                        user, form.Password, lockoutOnFailure: true);

                    if (!result.Succeeded) return Results.Unauthorized();

                    var roles = await userManager.GetRolesAsync(user);
                    var token = tokenService.GenerateToken(user, roles);

                    return Results.Ok(new { token });
                });

                // /register — replace SignInAsync with token return
                app.MapPost("/register", async (
                    RegisterUserDTO request,
                    UserManager<ApplicationUser> userManager,
                    ITokenService tokenService,
                    IUserService userService) =>
                {
                    var existing = await userManager.FindByEmailAsync(request.Email);
                    if (existing != null) return Results.Conflict("User already exists");

                    var user = new ApplicationUser { UserName = request.Email, Email = request.Email };
                    var createResult = await userManager.CreateAsync(user, request.Password);

                    if (!createResult.Succeeded)
                        return Results.BadRequest(createResult.Errors);

                    await userService.CreateDomainUserForApplicationUserAsync(
                        user,
                        new CreateOrUpdateUserDTO
                        {
                            DisplayName = request.DisplayName,
                            FirstName = request.FirstName ?? "",
                            LastName = request.LastName ?? ""
                        },
                        user.Id
                    );

                    var roles = await userManager.GetRolesAsync(user);
                    var token = tokenService.GenerateToken(user, roles);

                    return Results.Ok(new { token }); // Return token instead of signing in
                });

                app.MapGet("/login/oauth/google", async (HttpContext httpContext) =>
                {
                    await httpContext.ChallengeAsync(GoogleDefaults.AuthenticationScheme,
                        new AuthenticationProperties { RedirectUri = "/login/oauth/google/callback" });
                });

                app.MapGet("/login/oauth/google/callback", async (
                    HttpContext httpContext,
                    UserManager<ApplicationUser> userManager,
                    ITokenService tokenService,
                    IUserService userService) =>
                {
                    var result = await httpContext.AuthenticateAsync(IdentityConstants.ExternalScheme);

                    if (!result.Succeeded)
                        return Results.Unauthorized();

                    var email = result.Principal.FindFirst(ClaimTypes.Email)?.Value;
                    var googleId = result.Principal.FindFirst(ClaimTypes.NameIdentifier)?.Value;
                    var name = result.Principal.FindFirst(ClaimTypes.Name)?.Value;

                    if (email == null || googleId == null)
                        return Results.BadRequest("Missing Google claims");

                    var user = await userManager.FindByEmailAsync(email);
                    bool isNewUser = user == null;

                    if (isNewUser)
                    {
                        user = new ApplicationUser { UserName = email, Email = email };
                        var createResult = await userManager.CreateAsync(user);
                        if (!createResult.Succeeded)
                            return Results.BadRequest(createResult.Errors);
                    }

                    await userManager.AddLoginAsync(user, new UserLoginInfo("Google", googleId, "Google"));

                    // ✅ Check if domain user exists separately, not just isNewUser
                    var domainUserExists = await userService.DomainUserExistsAsync(user.Id);

                    if (!domainUserExists)
                    {
                        await userService.CreateDomainUserForApplicationUserAsync(
                            user,
                            new CreateOrUpdateUserDTO
                            {
                                FirstName = name ?? "",
                                LastName = "",
                                DisplayName = name ?? email
                            },
                            user.Id
                        );
                    }

                    // Generate JWT and redirect to frontend
                    var roles = await userManager.GetRolesAsync(user);
                    var token = tokenService.GenerateToken(user, roles);

                    return Results.Redirect($"http://localhost:5173/oauth/callback?token={token}");
                });

                app.MapGet("/test-access", (HttpContext httpContext) =>
                {
                    if (!httpContext.User.Identity?.IsAuthenticated ?? true)
                        return Results.Unauthorized();

                    var claims = httpContext.User.Claims
                        .Select(c => new { c.Type, c.Value });

                    return Results.Ok(claims);
                });
            }
        }
