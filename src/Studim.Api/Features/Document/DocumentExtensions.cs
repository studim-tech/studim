using FluentValidation;
using Studim.Api.Features.Document.CreateRequirement;
using Studim.Api.Features.Document.CreateType;
using Studim.Api.Features.Document.DownloadDocument;
using Studim.Api.Features.Document.GetAllDocuments;
using Studim.Api.Features.Document.GetAllRequirements;
using Studim.Api.Features.Document.GetAllTypes;
using Studim.Api.Features.Document.GetRequirement;
using Studim.Api.Features.Document.GetState;
using Studim.Api.Features.Document.GetType;
using Studim.Api.Features.Document.UpdateRequirement;
using Studim.Api.Features.Document.UpdateState;
using Studim.Api.Features.Document.UpdateType;

namespace Studim.Api.Features.Document;

public static class DocumentExtensions
{
    public static void AddDocumentServices(this IServiceCollection services)
    {
        services.AddScoped<IGetRequirementsHandler, GetRequirementsHandler>();
        services.AddScoped<IGetDocumentTypeHandler, GetDocumentTypeHandler>();
        services.AddScoped<IDownloadDocumentHandler, DownloadDocumentHandler>();
        
        services.AddScoped<IGetAllDocumentsHandler, GetAllDocumentsHandler>();
        services.AddScoped<IGetAllDocumentRequirementsHandler, GetAllDocumentRequirementsHandler>();
        services.AddScoped<IGetAllDocumentTypesHandler, GetAllDocumentTypesHandler>();
        services.AddScoped<IGetDocumentStateHandler, GetDocumentStateHandler>();
        
        services.AddScoped<ICreateDocumentTypeHandler, CreateDocumentTypeHandler>();
        services.AddScoped<IUpdateDocumentTypeHandler, UpdateDocumentTypeHandler>();
        services.AddScoped<ICreateDocumentRequirementHandler, CreateDocumentRequirementHandler>();
        services.AddScoped<IUpdateDocumentRequirementHandler, UpdateDocumentRequirementHandler>();
        services.AddScoped<IUpdateDocumentStateHandler, UpdateDocumentStateHandler>();
        
        services.AddScoped<IValidator<CreateDocumentTypeRequest>, CreateDocumentTypeValidator>();
        services.AddScoped<IValidator<UpdateDocumentTypeRequest>, UpdateDocumentTypeValidator>();
        services.AddScoped<IValidator<CreateDocumentRequirementRequest>, CreateDocumentRequirementValidator>();
        services.AddScoped<IValidator<UpdateDocumentRequirementRequest>, UpdateDocumentRequirementValidator>();
    }

    public static void MapDocumentEndpoints(this IEndpointRouteBuilder app)
    {
        var group = app
            .MapGroup("/documents")
            .WithTags("Documents")
            .RequireAuthorization();
        
        group.MapGetRequirementsEndpoints();
        group.MapGetDocumentTypeEndpoints();
        group.MapGetAllDocumentsEndpoints();
        group.MapGetAllDocumentRequirementsEndpoints();
        group.MapGetAllDocumentTypesEndpoints();
        group.MapCreateDocumentTypeEndpoints();
        group.MapUpdateDocumentTypeEndpoints();
        group.MapCreateDocumentRequirementEndpoints();
        group.MapUpdateDocumentRequirementEndpoints();
        group.MapUpdateDocumentStateEndpoints();
        group.MapGetDocumentStateEndpoints();
        group.MapDownloadDocumentEndpoints();
    }
}
