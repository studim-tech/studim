using Studim.Api.Domain;

namespace Studim.Api.Features.Document.UpdateRequirement;

public static class UpdateDocumentRequirementMapper
{
    public static UpdateDocumentRequirementResponse ToUpdateDocumentRequirementResponse(
        this DocumentRequirement requirement)
        => new(
            requirement.Id,
            requirement.DocumentTypeId,
            requirement.RequiredForStatus,
            requirement.IsMandatory,
            requirement.IsRequiredPhysicalCopy,
            requirement.DeadlineAt,
            requirement.UpdatedAt);
}
