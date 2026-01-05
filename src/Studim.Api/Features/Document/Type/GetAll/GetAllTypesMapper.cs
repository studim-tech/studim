using Studim.Api.Domain;

namespace Studim.Api.Features.Document.Type.GetAll;

public static class GetAllTypesMapper
{
    public static GetTypeResponse ToResponse(
        this DocumentType type) => new(
            type.Id, 
            type.Name, 
            type.Code, 
            type.Description, 
            type.CreatedAt, 
            type.UpdatedAt);
}