using Microsoft.EntityFrameworkCore;
using Studim.Api.Common.Interfaces;
using Studim.Api.Common.Result;
using Studim.Api.Infrastructure;

namespace Studim.Api.Features.Document.DownloadDocument;

public record DownloadDocumentResponse(
    Stream Content,
    string FileName,
    string ContentType,
    long SizeInBytes);

public record DownloadUrlResponse(
    string Url,
    DateTime ExpiresAt);

public interface IDownloadDocumentHandler
{
    /// <summary>
    /// Downloads a document blob as a stream.
    /// </summary>
    Task<Result<DownloadDocumentResponse>> DownloadAsync(long blobId, CancellationToken ct);

    /// <summary>
    /// Gets a presigned URL for downloading a document blob.
    /// </summary>
    Task<Result<DownloadUrlResponse>> GetDownloadUrlAsync(long blobId, TimeSpan? expiresIn, CancellationToken ct);
}

public class DownloadDocumentHandler(
    IFileStorage fileStorage,
    AppDbContext dbContext) : IDownloadDocumentHandler
{
    private static readonly TimeSpan DefaultExpiration = TimeSpan.FromHours(1);

    public async Task<Result<DownloadDocumentResponse>> DownloadAsync(long blobId, CancellationToken ct)
    {
        var blob = await dbContext.DocumentBlobs
            .AsNoTracking()
            .FirstOrDefaultAsync(b => b.Id == blobId, ct);

        if (blob is null)
            return DocumentErrors.BlobNotFound(blobId);

        var stream = await fileStorage.DownloadAsync(blob.BlobUri, ct);
        if (stream is null)
            return DocumentErrors.BlobNotFound(blobId);

        return new DownloadDocumentResponse(
            stream,
            blob.FileName,
            blob.ContentType,
            blob.SizeInBytes);
    }

    public async Task<Result<DownloadUrlResponse>> GetDownloadUrlAsync(
        long blobId,
        TimeSpan? expiresIn,
        CancellationToken ct)
    {
        var blob = await dbContext.DocumentBlobs
            .AsNoTracking()
            .FirstOrDefaultAsync(b => b.Id == blobId, ct);

        if (blob is null)
            return DocumentErrors.BlobNotFound(blobId);

        var expiration = expiresIn ?? DefaultExpiration;
        var url = await fileStorage.GetPresignedUrlAsync(blob.BlobUri, expiration, ct);

        return new DownloadUrlResponse(
            url, DateTime.UtcNow.Add(expiration));
    }
}
