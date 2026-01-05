using Studim.Api.Domain;

namespace Studim.Api.Features.Document.Type.GetById;

public static class GetByIdTypeMapper
{
    public static GetByIdTypeResponse ToResponse(
        this DocumentType type) => new(
            type.Id, 
            type.Name, 
            type.Code, 
            type.Description, 
            type.CreatedAt, 
            type.UpdatedAt);
}