using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace BugTracker.Infrastructure.Extensions;

public static class RedisCacheExtensions
{
    public static IServiceCollection AddRedisCache(
        this IServiceCollection services,
        IConfiguration configuration)
    {
        var connectionString =
            configuration["REDIS_CONNECTION"]
            ?? configuration.GetConnectionString("Redis")
            ?? configuration["Redis:Configuration"]
            ?? "localhost:6379";

        Console.WriteLine(
    $"[Redis] Source: {(configuration["REDIS_CONNECTION"] != null ? "REDIS_CONNECTION" : "appsettings.json")}");
        Console.WriteLine($"[Redis] Host: {connectionString.Split(':')[0]}");

        services.AddStackExchangeRedisCache(options =>
        {
            options.Configuration = connectionString;
            options.InstanceName = configuration["Redis:InstanceName"] ?? "BugTracker:";
        });

        return services;
    }
}