using Studim.Api.Domain;

namespace Studim.Api.Features.Student.UploadDocument;

public static class UploadStudentDocumentMapper
{
    public static UploadStudentDocumentResponse ToUploadStudentDocumentResponse(this StudentDocument document)
        => new(
            document.Id,
            document.DocumentRequirementId,
            document.State,
            document.Blobs.Select(b => b.ToDocumentBlobResponse()).ToList(),
            document.CreatedAt);
}
