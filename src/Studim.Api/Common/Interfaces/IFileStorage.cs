namespace Studim.Api.Common.Interfaces;

/// <summary>
/// Represents the result of a file upload operation.
/// </summary>
public record UploadResult(
    string BlobUri,
    string FileName,
    string ContentType,
    long SizeInBytes);

/// <summary>
/// Abstraction for file storage operations.
/// </summary>
public interface IFileStorage
{
    /// <summary>
    /// Uploads a file to storage.
    /// </summary>
    /// <param name="stream">File content stream.</param>
    /// <param name="fileName">Original file name.</param>
    /// <param name="contentType">MIME type of the file.</param>
    /// <param name="folder">Optional folder/prefix for organizing files.</param>
    /// <param name="ct">Cancellation token.</param>
    /// <returns>Upload result with blob URI and metadata.</returns>
    Task<UploadResult> UploadAsync(
        Stream stream,
        string fileName,
        string contentType,
        string? folder = null,
        CancellationToken ct = default);

    /// <summary>
    /// Downloads a file from storage.
    /// </summary>
    /// <param name="blobUri">The URI/path of the blob.</param>
    /// <param name="ct">Cancellation token.</param>
    /// <returns>Stream containing file content, or null if not found.</returns>
    Task<Stream?> DownloadAsync(string blobUri, CancellationToken ct = default);

    /// <summary>
    /// Deletes a file from storage.
    /// </summary>
    /// <param name="blobUri">The URI/path of the blob.</param>
    /// <param name="ct">Cancellation token.</param>
    /// <returns>True if deleted, false if not found.</returns>
    Task<bool> DeleteAsync(string blobUri, CancellationToken ct = default);

    /// <summary>
    /// Generates a presigned URL for temporary access to a file.
    /// </summary>
    /// <param name="blobUri">The URI/path of the blob.</param>
    /// <param name="expiresIn">How long the URL should be valid.</param>
    /// <param name="ct">Cancellation token.</param>
    /// <returns>Presigned URL for download.</returns>
    Task<string> GetPresignedUrlAsync(
        string blobUri,
        TimeSpan? expiresIn = null,
        CancellationToken ct = default);

    /// <summary>
    /// Checks if a file exists in storage.
    /// </summary>
    /// <param name="blobUri">The URI/path of the blob.</param>
    /// <param name="ct">Cancellation token.</param>
    /// <returns>True if exists, false otherwise.</returns>
    Task<bool> ExistsAsync(string blobUri, CancellationToken ct = default);
}
