namespace BugTracker.Infrastructure.Configurations;

public class S3Settings
{
    public string ServiceUrl { get; set; } = string.Empty;
    public string PublicServiceUrl { get; set; } = string.Empty;
    public string AccessKey { get; set; } = string.Empty;
    public string SecretKey { get; set; } = string.Empty;
    public string BucketName { get; set; } = string.Empty;
    public string Region { get; set; } = string.Empty;
}