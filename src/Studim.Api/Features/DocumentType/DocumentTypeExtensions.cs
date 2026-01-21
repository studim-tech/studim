using FluentValidation;
using Studim.Api.Features.DocumentType.Create;
using Studim.Api.Features.DocumentType.GetAll;
using Studim.Api.Features.DocumentType.GetById;
using Studim.Api.Features.DocumentType.Update;

namespace Studim.Api.Features.DocumentType;

public static class DocumentTypeExtensions
{
    public static void AddDocumentTypeServices(this IServiceCollection services)
    {
        services.AddScoped<ICreateHandler, CreateHandler>();
        services.AddScoped<IGetAllHandler, GetAllHandler>();
        services.AddScoped<IGetByIdHandler, GetByIdHandler>();
        services.AddScoped<IUpdateHandler, UpdateHandler>();
        
        services.AddScoped<IValidator<DocumentTypeCreateRequest>, DocumentTypeCreateValidator>();
        services.AddScoped<IValidator<DocumentTypeUpdateRequest>, DocumentTypeUpdateValidator>();
    }

    public static void MapDocumentTypeEndpoints(this IEndpointRouteBuilder app)
    {
        var group = app.MapGroup("/document-types");
        
        group.MapCreateEndpoint();
        group.MapGetAllEndpoint();
        group.MapGetByIdEndpoint();
        group.MapUpdateEndpoint();
    }
}
