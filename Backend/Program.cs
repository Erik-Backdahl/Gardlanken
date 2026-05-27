using Azure.Core;
using Azure.Messaging;
using Backend.EndpointMappings;
using Backend.Repositories;
using Backend.Repositories.IRepositories;
using Backend.Services;
using Backend.Services.IServices;
using DotNetEnv;
using Maaker.Data;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Authentication.Google;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using Prometheus;
using Scalar.AspNetCore;
using System.Security.Claims;
using System.Text;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace Maaker
{
    class Program
    {
        static async Task Main(string[] args)
        {
            var currentDir = Directory.GetCurrentDirectory();
            var parentDir = Directory.GetParent(currentDir)!.FullName;
            var envPath = Path.Combine(parentDir, ".env");

            if (File.Exists(envPath))
            {
                Env.Load(envPath);
            }

            var password = Environment.GetEnvironmentVariable("SA_PASSWORD")
                ?? throw new Exception("SA_PASSWORD missing");

            var corsPath = Environment.GetEnvironmentVariable("Cors_Path")
                ?? throw new Exception("Cors_Path missing");

            var server = Environment.GetEnvironmentVariable("DB_HOST") ?? "localhost";


            var connectionString = $"Server={server},1433;Database=MaakerDb;User Id=sa;Password={password};TrustServerCertificate=True;";

            var builder = WebApplication.CreateBuilder(args);

            builder.Services
                .AddIdentity<ApplicationUser, IdentityRole>()
                .AddEntityFrameworkStores<MaakerDbContext>()
                .AddDefaultTokenProviders();

            builder.Services.AddHttpClient("JsonPlaceHolder", clientOptions =>
            {
                clientOptions.BaseAddress = new Uri(corsPath);
            });

            builder.Services.AddCors(options =>
            {
                options.AddPolicy("ReactAppCors", policy =>
                {
                    policy.WithOrigins(corsPath)
                        .AllowAnyMethod()
                        .AllowAnyHeader()
                        .AllowCredentials();
                });
            });

            builder.Services.AddDbContext<MaakerDbContext>(options =>
            {
                options.UseSqlServer(connectionString, x => x.UseNetTopologySuite());
            });


            // Remove this block entirely:
            // builder.Services.AddAuthentication(options => { ... }).AddGoogle(...)

            // Replace with:
            builder.Services.AddAuthentication(options =>
            {
                options.DefaultAuthenticateScheme = JwtBearerDefaults.AuthenticationScheme;
                options.DefaultChallengeScheme = JwtBearerDefaults.AuthenticationScheme;
            })
            .AddJwtBearer(options =>
            {
                options.TokenValidationParameters = new TokenValidationParameters
                {
                    ValidateIssuer = true,
                    ValidateAudience = true,
                    ValidateLifetime = true,
                    ValidateIssuerSigningKey = true,
                    ValidIssuer = builder.Configuration["Jwt:Issuer"],
                    ValidAudience = builder.Configuration["Jwt:Audience"],
                    IssuerSigningKey = new SymmetricSecurityKey(
                        Encoding.UTF8.GetBytes(builder.Configuration["Jwt:Secret"]!))
                };
            })
            .AddGoogle(googleOptions =>
            {
                googleOptions.ClientId = builder.Configuration["Authentication:Google:ClientId"]!;
                googleOptions.ClientSecret = builder.Configuration["Authentication:Google:ClientSecret"]!;
                googleOptions.SaveTokens = true;
                googleOptions.SignInScheme = IdentityConstants.ExternalScheme;
            });

            // Register the token service
            builder.Services.AddScoped<ITokenService, TokenService>();

            builder.Services.AddAuthorization();


            builder.Services.Configure<IdentityOptions>(options =>
            {
                // Password settings
                options.Password.RequireDigit = true;
                options.Password.RequireLowercase = true;
                options.Password.RequireUppercase = true;
                options.Password.RequiredLength = 8;
                options.Password.RequireNonAlphanumeric = false;

                // Lockout settings
                options.Lockout.DefaultLockoutTimeSpan = TimeSpan.FromMinutes(5);
                options.Lockout.MaxFailedAccessAttempts = 5;
                options.Lockout.AllowedForNewUsers = true;

                // User settings
                options.User.RequireUniqueEmail = true;
            });

            builder.Services.ConfigureHttpJsonOptions(o =>
                o.SerializerOptions.Converters.Add(new JsonStringEnumConverter(JsonNamingPolicy.SnakeCaseLower)));


            // Register services
            // Repositories
            builder.Services.AddScoped<ICheckoutRepository, CheckoutRepository>();
            builder.Services.AddScoped<IConvertUserRepository, ConvertUserRepository>();
            builder.Services.AddScoped<IFollowRepository, FollowRepository>();
            builder.Services.AddScoped<INewUserRepository, NewUserRepository>();
            builder.Services.AddScoped<IPictureRepostitory, PictureRepository>();
            builder.Services.AddScoped<IProductRepository, ProductRepository>();
            builder.Services.AddScoped<IRekoRingRepository, RekoRingRepository>();
            builder.Services.AddScoped<ILocationRepository, LocationRepository>();

            // Services
            builder.Services.AddScoped<ICheckoutService, CheckoutService>();
            builder.Services.AddScoped<IConvertUserService, ConvertUserService>();
            builder.Services.AddScoped<INewUserService, NewUserService>();
            builder.Services.AddScoped<IPictureService, PictureService>();
            builder.Services.AddScoped<IProductService, ProductService>();
            builder.Services.AddScoped<IRekoRingService, RekoRingService>();
            builder.Services.AddScoped<IProfileService, ProfileService>();
            builder.Services.AddScoped<ITestservices, TestService>();
            builder.Services.AddScoped<Mockdata>();
            builder.Services.AddScoped<ILocationService, LocationService>();

            //dumbshit:
            builder.Services.AddHttpClient<GeocodingService>();
            builder.Services.AddScoped<GeocodingService>();

            var app = builder.Build();


            // Retry migration Makes sure that the db has time to start
            using (var scope = app.Services.CreateScope())
            {
                var db = scope.ServiceProvider.GetRequiredService<MaakerDbContext>();

                int retries = 0;
                while (retries < 30)
                {
                    try
                    {
                        db.Database.Migrate();
                        break;
                    }
                    catch
                    {
                        retries++;
                        if (retries >= 30)
                            throw;

                        Console.WriteLine($"Database not ready... retry {retries}/30");
                        await Task.Delay(1000);
                    }
                }
            }

            if (app.Environment.IsDevelopment())
            {
                app.MapOpenApi();
                app.MapScalarApiReference();

                /* app.Use(async (context, next) =>
                {
                    // Simulate an authenticated user
                    var claims = new List<Claim>
                    {
                        new Claim(ClaimTypes.NameIdentifier, "mock-user-id"),
                        new Claim(ClaimTypes.Email, "mockuser@example.com"),
                        new Claim(ClaimTypes.Name, "Mock User")
                    };

                    var identity = new ClaimsIdentity(claims, "mock");
                    context.User = new ClaimsPrincipal(identity);

                    await next();
                }); */
            }

            app.UseHttpsRedirection();
            app.UseRouting();

            app.UseHttpMetrics();
            app.UseMetricServer();

            app.UseCors("ReactAppCors");
            app.Use(async (httpContext, next) =>
            {
                var authHeader = httpContext.Request.Headers["Authorization"].ToString();
                Console.WriteLine(authHeader);
                Console.WriteLine("///////////////////////////////////////////////////////");
                Console.WriteLine("PATH: " + httpContext.Request.Path);
                Console.WriteLine("connected \t\t" + DateTime.Now + "\t");
                Console.WriteLine("Auth header: " + httpContext.Request.Headers["Authorization"]);
                Console.WriteLine("IsAuthenticated: " + httpContext.User.Identity?.IsAuthenticated);
                await next();
            });
            app.UseAuthentication();
            app.UseAuthorization();

            app.Use(async (httpContext, next) =>
            {
                Console.WriteLine("///////////////////////////////////////////////////////");
                Console.WriteLine("PATH: " + httpContext.Request.Path);
                Console.WriteLine("connected \t\t" + DateTime.Now + "\t");
                await next();
            });
            app.MapGet("/health", () => Results.Ok());



            AuthenticationMapping.ConfigureEndpoints(app);
            CheckoutMapping.ConfigureEndpoints(app);
            ConvertUserMapping.ConfigureEndpoints(app);
            PictureMapping.ConfigureEndpoints(app);
            ProductMapping.ConfigureEndpoints(app);
            RekoRingMapping.ConfigureEndpoints(app);
            ProfileMapping.ConfigureEndpoints(app);
            TestMappings.ConfigureEndpoints(app);
            LocationMapping.ConfigureEndpoints(app);

            // Run ONCE at the end
            app.Run();
        }
    }
}
