using BugTracker.API.Extensions;
using BugTracker.API.Middleware;
using BugTracker.API.Services;
using BugTracker.Application;
using BugTracker.Application.Interfaces.Services;
using BugTracker.Infrastructure;
using BugTracker.Infrastructure.Extensions;
using Microsoft.OpenApi.Models;
using Serilog;

namespace BugTracker.API;

public class Program
{
    public static async Task Main(string[] args)
    {
        var builder = WebApplication.CreateBuilder(args);

        builder.Services.AddHttpClient();

        var connectionString = builder.Configuration["CONNECTIONSTRINGS__DEFAULTCONNECTION"];
        var jwtSecret = builder.Configuration["JWT_SECRET"];
        var minioAccessKey = builder.Configuration["MINIO_ACCESS_KEY"];
        var minioSecretKey = builder.Configuration["MINIO_SECRET_KEY"];

        if (!string.IsNullOrWhiteSpace(connectionString))
            builder.Configuration["ConnectionStrings:DefaultConnection"] = connectionString;

        if (!string.IsNullOrWhiteSpace(jwtSecret))
            builder.Configuration["Jwt:SecretKey"] = jwtSecret;

        if (!string.IsNullOrWhiteSpace(minioAccessKey))
            builder.Configuration["S3:AccessKey"] = minioAccessKey;

        if (!string.IsNullOrWhiteSpace(minioSecretKey))
            builder.Configuration["S3:SecretKey"] = minioSecretKey;
        // Serilog
        Log.Logger = new LoggerConfiguration()
            .ReadFrom.Configuration(builder.Configuration)
            .Enrich.FromLogContext()
            .CreateLogger();

        builder.Host.UseSerilog();

        // 1. Enregistrement des services
        builder.Services.AddApplication();
        builder.Services.AddInfrastructure(builder.Configuration);
        builder.Services.AddJwtBearerAuthentication(builder.Configuration);
        builder.Services.AddAuthorizationPolicies();

        if (!builder.Configuration.GetValue<bool>(
        "PerformanceTesting:DisableRateLimiting"))
        {
            builder.Services.AddBugTrackerRateLimiting();
        }
        builder.Services.AddBugTrackerHealthChecks(builder.Configuration);
        builder.Services.AddBugTrackerOpenTelemetry(builder.Configuration,builder.Environment);

        builder.Services.AddCors(options =>
        {
            options.AddPolicy("FrontendCorsPolicy", policy =>
            {
                var allowedOrigins = builder.Configuration
                    .GetSection("Cors:AllowedOrigins")
                    .Get<string[]>();

                policy
                    .WithOrigins(allowedOrigins ?? Array.Empty<string>())
                    .AllowAnyHeader()
                    .AllowAnyMethod();
            });
        });

        builder.Services.AddHttpContextAccessor();
        builder.Services.AddScoped<ICurrentUserService, CurrentUserService>();

        builder.Services.AddControllers();
        builder.Services.AddEndpointsApiExplorer();

        builder.Services.AddSwaggerGen(options =>
        {
            options.AddSecurityDefinition("Bearer", new OpenApiSecurityScheme
            {
                Name = "Authorization",
                Type = SecuritySchemeType.Http,
                Scheme = "Bearer",
                BearerFormat = "JWT",
                In = ParameterLocation.Header,
                Description = "Entrez votre JWT."
            });

            options.AddSecurityRequirement(new OpenApiSecurityRequirement
            {
                {
                    new OpenApiSecurityScheme
                    {
                        Reference = new OpenApiReference
                        {
                            Type = ReferenceType.SecurityScheme,
                            Id = "Bearer"
                        }
                    },
                    Array.Empty<string>()
                }
            });
        });

        var app = builder.Build();

        var rateLimitingEnabled = !builder.Configuration.GetValue<bool>(
                                  "PerformanceTesting:DisableRateLimiting");

        app.UseMiddleware<GlobalExceptionMiddleware>();
        app.UseMiddleware<SecurityHeadersMiddleware>();

        if (app.Environment.IsDevelopment())
        {
            await app.Services.UseDatabaseSeederAsync();

            app.UseSwagger();
            app.UseSwaggerUI();
        }

        app.UseHttpsRedirection();
        app.UseCors("FrontendCorsPolicy");

        app.UseAuthentication();
        app.UseAuthorization();

        if (rateLimitingEnabled)
        {
            app.UseRateLimiter();
        }

        app.UseBugTrackerHealthChecks();

        app.MapControllers();



        app.MapGet("/debug/outbound-ip", async (HttpClient httpClient) =>
        {
            var ip = await httpClient.GetStringAsync("https://api.ipify.org");
            return Results.Ok(new { outboundIp = ip });
        });


        await app.RunAsync();
    }
}