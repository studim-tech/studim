using Studim.Api.Domain;

namespace Studim.Api.Features.DocumentType;

public static class DocumentTypeMapper
{
    public static DocumentTypeResponse ToResponse(this Domain.DocumentType type)
        => new(
            type.Id,
            type.Name,
            type.Code,
            type.Stage,
            type.Description,
            type.DeadlineAt,
            type.CreatedAt,
            type.UpdatedAt);

    public static DocumentTypeListItem ToListItem(this Domain.DocumentType type)
        => new(
            type.Id,
            type.Name,
            type.Code,
            type.Stage,
            type.Description,
            type.DeadlineAt,
            type.CreatedAt,
            type.UpdatedAt);
}
