using Studim.Api.Domain;

namespace Studim.Api.Features.Document.Type.Create;

public static class CreateTypeMapper
{
    public static CreateTypeResponse ToResponse(
        this DocumentType type) => new(
            type.Id,
            type.Name,
            type.Code,
            type.Description,
            type.CreatedAt);
}
