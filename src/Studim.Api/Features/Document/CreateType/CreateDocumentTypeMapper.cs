using Studim.Api.Domain;

namespace Studim.Api.Features.Document.CreateType;

public static class CreateDocumentTypeMapper
{
    public static CreateDocumentTypeResponse ToCreateDocumentTypeResponse(this DocumentType type)
        => new(
            type.Id,
            type.Name,
            type.Code,
            type.Description,
            type.CreatedAt);
}
