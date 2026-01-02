using Studim.Api.Domain;
using Studim.Api.Features.Document.GetType;

namespace Studim.Api.Features.Document.GetAllTypes;

public static class GetAllDocumentTypesMapper
{
    public static GetDocumentTypeResponse ToDocumentTypeDetailResponse(this DocumentType type)
        => new(type.Id, type.Name, type.Code, type.Description, type.CreatedAt, type.UpdatedAt);
}