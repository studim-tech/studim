using Microsoft.Extensions.Options;
using Minio;
using Minio.DataModel.Args;
using Studim.Api.Common.Configurations;
using Studim.Api.Common.Interfaces;

namespace Studim.Api.Infrastructure;

/// <summary>
/// MinIO implementation of file storage.
/// </summary>
public class MinioFileStorage(
    IMinioClient client, IOptions<MinioOptions> options, ILogger<MinioFileStorage> logger) : IFileStorage
{
    private readonly MinioOptions _options = options.Value;
    private bool _bucketInitialized;

    public async Task<UploadResult> UploadAsync(
        Stream stream,
        string fileName,
        string contentType,
        string? folder = null,
        CancellationToken ct = default)
    {
        await EnsureBucketExistsAsync(ct);

        var objectName = GenerateObjectName(fileName, folder);
        var size = stream.Length;

        var args = new PutObjectArgs()
            .WithBucket(_options.BucketName)
            .WithObject(objectName)
            .WithStreamData(stream)
            .WithObjectSize(size)
            .WithContentType(contentType);

        await client.PutObjectAsync(args, ct);

        logger.LogInformation(
            "Uploaded file {FileName} to {ObjectName}, size: {Size} bytes",
            fileName, objectName, size);

        return new UploadResult(
            BlobUri: objectName,
            FileName: fileName,
            ContentType: contentType,
            SizeInBytes: size);
    }

    public async Task<Stream?> DownloadAsync(string blobUri, CancellationToken ct = default)
    {
        try
        {
            var memoryStream = new MemoryStream();

            var args = new GetObjectArgs()
                .WithBucket(_options.BucketName)
                .WithObject(blobUri)
                .WithCallbackStream(stream => stream.CopyTo(memoryStream));

            await client.GetObjectAsync(args, ct);
            memoryStream.Position = 0;

            return memoryStream;
        }
        catch (Minio.Exceptions.ObjectNotFoundException)
        {
            logger.LogWarning("File not found: {BlobUri}", blobUri);
            return null;
        }
    }

    public async Task<bool> DeleteAsync(string blobUri, CancellationToken ct = default)
    {
        try
        {
            var args = new RemoveObjectArgs()
                .WithBucket(_options.BucketName)
                .WithObject(blobUri);

            await client.RemoveObjectAsync(args, ct);

            logger.LogInformation("Deleted file: {BlobUri}", blobUri);
            return true;
        }
        catch (Minio.Exceptions.ObjectNotFoundException)
        {
            logger.LogWarning("File not found for deletion: {BlobUri}", blobUri);
            return false;
        }
    }

    public async Task<string> GetPresignedUrlAsync(
        string blobUri,
        TimeSpan? expiresIn = null,
        CancellationToken ct = default)
    {
        var expiry = (int)(expiresIn ?? _options.PresignedUrlExpiration).TotalSeconds;

        var args = new PresignedGetObjectArgs()
            .WithBucket(_options.BucketName)
            .WithObject(blobUri)
            .WithExpiry(expiry);

        return await client.PresignedGetObjectAsync(args);
    }

    public async Task<bool> ExistsAsync(string blobUri, CancellationToken ct = default)
    {
        try
        {
            var args = new StatObjectArgs()
                .WithBucket(_options.BucketName)
                .WithObject(blobUri);

            await client.StatObjectAsync(args, ct);
            return true;
        }
        catch (Minio.Exceptions.ObjectNotFoundException)
        {
            return false;
        }
    }

    private async Task EnsureBucketExistsAsync(CancellationToken ct)
    {
        if (_bucketInitialized)
            return;

        var existsArgs = new BucketExistsArgs()
            .WithBucket(_options.BucketName);

        var exists = await client.BucketExistsAsync(existsArgs, ct);

        if (!exists)
        {
            var makeArgs = new MakeBucketArgs()
                .WithBucket(_options.BucketName);

            await client.MakeBucketAsync(makeArgs, ct);

            logger.LogInformation("Created bucket: {BucketName}", _options.BucketName);
        }

        _bucketInitialized = true;
    }

    private static string GenerateObjectName(string fileName, string? folder)
    {
        var sanitizedFileName = SanitizeFileName(fileName);
        var uniqueName = $"{Guid.NewGuid():N}_{sanitizedFileName}";

        return string.IsNullOrEmpty(folder)
            ? uniqueName
            : $"{folder.Trim('/')}/{uniqueName}";
    }

    private static string SanitizeFileName(string fileName)
    {
        var invalidChars = Path.GetInvalidFileNameChars();
        var sanitized = string.Join("_", fileName.Split(invalidChars, StringSplitOptions.RemoveEmptyEntries));
        return sanitized.Length > 100 ? sanitized[..100] : sanitized;
    }
}
