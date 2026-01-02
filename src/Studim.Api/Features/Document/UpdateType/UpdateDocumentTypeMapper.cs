using Studim.Api.Domain;

namespace Studim.Api.Features.Document.UpdateType;

public static class UpdateDocumentTypeMapper
{
    public static UpdateDocumentTypeResponse ToUpdateDocumentTypeResponse(this DocumentType type)
        => new(
            type.Id,
            type.Name,
            type.Code,
            type.Description,
            type.UpdatedAt);
}
