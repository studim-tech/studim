using Studim.Api.Domain;

namespace Studim.Api.Features.Student.GetDocuments;

public static class GetStudentDocumentsMapper
{
    public static GetStudentDocumentsResponse ToGetStudentDocumentsResponse(
        this IEnumerable<StudentDocument> documents)
        => new(documents.Select(d => d.ToStudentDocumentResponse()).ToList());

    public static StudentDocumentResponse ToStudentDocumentResponse(this StudentDocument document)
        => new(
            document.Id,
            document.DocumentRequirementId,
            document.DocumentRequirement?.DocumentType?.Name,
            document.DocumentRequirement?.DocumentType?.Code,
            document.State,
            document.DocumentRequirement?.IsMandatory ?? false,
            document.DocumentRequirement?.IsRequiredPhysicalCopy ?? false,
            document.DocumentRequirement?.DeadlineAt,
            document.Blobs.Select(b => b.ToDocumentBlobResponse()).ToList(),
            document.CreatedAt,
            document.UpdatedAt);
}
