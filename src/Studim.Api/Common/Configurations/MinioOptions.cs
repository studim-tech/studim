namespace Studim.Api.Common.Configurations;

/// <summary>
/// Configuration options for MinIO storage.
/// </summary>
public class MinioOptions
{
    public const string SectionName = "FileStorage:Minio";

    /// <summary>
    /// MinIO server endpoint (e.g., "localhost:9000").
    /// </summary>
    public string Endpoint { get; init; } = "localhost:9000";

    /// <summary>
    /// Access key (username).
    /// </summary>
    public string AccessKey { get; init; } = "admin";

    /// <summary>
    /// Secret key (password).
    /// </summary>
    public string SecretKey { get; init; } = "password123";

    /// <summary>
    /// Default bucket name for storing files.
    /// </summary>
    public string BucketName { get; init; } = "studim-documents";

    /// <summary>
    /// Use HTTPS for connections.
    /// </summary>
    public bool UseSsl { get; init; } = false;

    /// <summary>
    /// Default expiration time for presigned URLs.
    /// </summary>
    public TimeSpan PresignedUrlExpiration { get; init; } = TimeSpan.FromHours(1);
}
