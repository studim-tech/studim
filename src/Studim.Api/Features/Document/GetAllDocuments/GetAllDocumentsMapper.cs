using Studim.Api.Domain;

namespace Studim.Api.Features.Document.GetAllDocuments;

public static class GetAllDocumentsMapper
{
    public static GetAllDocumentsResponse ToGetAllDocumentsResponse(this StudentDocument document)
        => new(
            document.Id,
            document.StudentId,
            document.Student?.FirstName,
            document.Student?.LastName,
            document.DocumentRequirementId,
            document.State,
            document.DocumentRequirement?.IsMandatory ?? false,
            document.DocumentRequirement?.IsRequiredPhysicalCopy ?? false,
            document.Blobs.Count,
            document.Blobs.Select(b => b.ToDocumentBlobSummary()).ToList(),
            document.CreatedAt,
            document.UpdatedAt,
            document.StateChangedAt);

    private static DocumentBlobSummary ToDocumentBlobSummary(this DocumentBlob blob)
        => new(
            blob.Id,
            blob.FileName,
            blob.ContentType,
            blob.SizeInBytes,
            blob.UploadedAt);
}
