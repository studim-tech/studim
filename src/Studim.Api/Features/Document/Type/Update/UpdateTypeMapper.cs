using Studim.Api.Domain;
using Studim.Api.Features.Document.Type.Update;

namespace Studim.Api.Features.Document.UpdateType;

public static class UpdateTypeMapper
{
    public static UpdateTypeResponse ToResponse(this DocumentType type)
        => new(
            type.Id,
            type.Name,
            type.Code,
            type.Description,
            type.UpdatedAt);
}
