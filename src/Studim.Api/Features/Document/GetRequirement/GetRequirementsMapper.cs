using Studim.Api.Domain;

namespace Studim.Api.Features.Document.GetRequirement;

public static class GetRequirementsMapper
{
    public static GetDocumentRequirementResponse ToResponse(
        this DocumentRequirement requirement)
        => new(
            requirement.Id,
            requirement.DocumentType?.ToDocumentTypeResponse(),
            requirement.IsMandatory,
            requirement.IsRequiredPhysicalCopy,
            requirement.DeadlineAt,
            requirement.RequiredForStatus);
    
    private static DocumentTypeResponse? ToDocumentTypeResponse(this DocumentType? type)
        => type is null
            ? null
            : new DocumentTypeResponse(type.Id, type.Name, type.Code, type.Description);
}
