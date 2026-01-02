using Studim.Api.Domain;

namespace Studim.Api.Features.Document.CreateRequirement;

public static class CreateDocumentRequirementMapper
{
    public static CreateDocumentRequirementResponse ToCreateDocumentRequirementResponse(
        this DocumentRequirement requirement)
        => new(
            requirement.Id,
            requirement.DocumentTypeId,
            requirement.RequiredForStatus,
            requirement.IsMandatory,
            requirement.IsRequiredPhysicalCopy,
            requirement.DeadlineAt,
            requirement.CreatedAt);
}
