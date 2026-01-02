using Studim.Api.Domain;

namespace Studim.Api.Features.Document.GetType;

public static class GetDocumentTypeMapper
{
    public static GetDocumentTypeDetailResponse ToDocumentTypeDetailResponse(this DocumentType type)
        => new(type.Id, type.Name, type.Code, type.Description, type.CreatedAt, type.UpdatedAt);
}