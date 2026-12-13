using Amazon.S3;
using BugTracker.Application.Interfaces.Services;
using BugTracker.Infrastructure.Configurations;
using BugTracker.Infrastructure.Services;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Options;

namespace BugTracker.Infrastructure.Extensions;

public static class S3Configuration
{
    public static IServiceCollection AddS3Storage(this IServiceCollection services,IConfiguration configuration)
    {
        services.Configure<S3Settings>(configuration.GetSection("S3"));

        services.PostConfigure<S3Settings>(settings =>
        {
            settings.ServiceUrl =
                configuration["S3_SERVICEURL"] ?? settings.ServiceUrl;

            settings.PublicServiceUrl =
                configuration["S3_PUBLICSERVICEURL"] ?? settings.PublicServiceUrl;

            settings.AccessKey =
                configuration["S3_ACCESSKEY"] ?? settings.AccessKey;

            settings.SecretKey =
                configuration["S3_SECRETKEY"] ?? settings.SecretKey;

            settings.BucketName =
                configuration["S3_BUCKETNAME"] ?? settings.BucketName;

            settings.Region =
                configuration["S3_REGION"] ?? settings.Region;
        });

        // Client interne : opérations de stockage
        services.AddSingleton<IAmazonS3>(sp =>
        {
            var settings = sp
                .GetRequiredService<IOptions<S3Settings>>()
                .Value;

            return CreateS3Client(settings, settings.ServiceUrl);
        });

        // Client public : génération des URLs présignées
        services.AddKeyedSingleton<IAmazonS3>("PresignedUrl", (sp, key) =>
        {
            var settings = sp
                .GetRequiredService<IOptions<S3Settings>>()
                .Value;

            return CreateS3Client(settings, settings.PublicServiceUrl);
        });

        services.AddScoped<IFileStorageService, S3FileStorageService>();

        return services;
    }

    private static IAmazonS3 CreateS3Client(
        S3Settings settings,
        string serviceUrl)
    {
        var s3Config = new AmazonS3Config
        {
            ServiceURL = serviceUrl,
            ForcePathStyle = true,
            AuthenticationRegion = settings.Region
        };

        return new AmazonS3Client(
            settings.AccessKey,
            settings.SecretKey,
            s3Config);
    }
}