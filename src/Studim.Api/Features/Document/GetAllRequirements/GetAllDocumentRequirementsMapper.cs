using Studim.Api.Domain;

namespace Studim.Api.Features.Document.GetAllRequirements;

public static class GetAllDocumentRequirementsMapper
{
    public static GetAllDocumentRequirementsResponse ToGetAllDocumentRequirementsResponse(
        this DocumentRequirement requirement)
        => new(
            requirement.Id,
            requirement.DocumentType?.ToDocumentTypeResponse(),
            requirement.RequiredForStatus,
            requirement.IsMandatory,
            requirement.IsRequiredPhysicalCopy,
            requirement.DeadlineAt,
            requirement.CreatedAt,
            requirement.UpdatedAt);
    
    public static DocumentTypeResponse? ToDocumentTypeResponse(this DocumentType? type)
        => type is null
            ? null
            : new DocumentTypeResponse(type.Id, type.Name, type.Code, type.Description);
}
