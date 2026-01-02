using Studim.Api.Domain;

namespace Studim.Api.Features.Document.GetAllRequirements;

public static class GetAllDocumentRequirementsMapper
{
    public static GetAllDocumentRequirementsResponse ToGetAllDocumentRequirementsResponse(
        this DocumentRequirement requirement)
        => new(
            requirement.Id,
            requirement.RequiredForStatus,
            requirement.IsMandatory,
            requirement.IsRequiredPhysicalCopy,
            requirement.DeadlineAt,
            requirement.CreatedAt,
            requirement.UpdatedAt);
}
