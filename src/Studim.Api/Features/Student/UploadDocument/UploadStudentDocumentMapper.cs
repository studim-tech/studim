using Studim.Api.Domain;

namespace Studim.Api.Features.Student.UploadDocument;

public static class UploadStudentDocumentMapper
{
    public static UploadStudentDocumentResponse ToUploadStudentDocumentResponse(this StudentDocument document)
        => new(
            document.Id,
            document.DocumentRequirementId,
            document.State,
            document.Blobs.Select(b => b.ToUploadedDocumentBlobResponse()).ToList(),
            document.CreatedAt);

    public static UploadedDocumentBlobResponse ToUploadedDocumentBlobResponse(this DocumentBlob blob)
        => new(
            blob.Id,
            blob.FileName,
            blob.ContentType,
            blob.SizeInBytes,
            blob.BlobUri,
            blob.UploadedAt);
}
