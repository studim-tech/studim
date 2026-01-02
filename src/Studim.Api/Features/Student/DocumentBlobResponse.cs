using Studim.Api.Domain;

namespace Studim.Api.Features.Student;

/// <summary>
/// Shared DTO for document blob information used across Student slices.
/// </summary>
public record DocumentBlobResponse(
    long Id,
    string FileName,
    string ContentType,
    long SizeInBytes,
    string BlobUri,
    DateTime UploadedAt);

public static class DocumentBlobMapper
{
    public static DocumentBlobResponse ToDocumentBlobResponse(this DocumentBlob blob)
        => new(
            blob.Id,
            blob.FileName,
            blob.ContentType,
            blob.SizeInBytes,
            blob.BlobUri,
            blob.UploadedAt);
}
