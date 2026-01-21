using FluentValidation;
using Studim.Api.Features.Document.Create;
using Studim.Api.Features.Document.File.Create;
using Studim.Api.Features.Document.File.Delete;
using Studim.Api.Features.Document.File.GetAll;
using Studim.Api.Features.Document.GetAll;
using Studim.Api.Features.Document.Me.Create;
using Studim.Api.Features.Document.Me.GetAll;
using Studim.Api.Features.Document.State.GetHistory;
using Studim.Api.Features.Document.State.GetNext;
using Studim.Api.Features.Document.State.Update;

namespace Studim.Api.Features.Document;

public static class DocumentExtensions
{
    public static void AddDocumentServices(this IServiceCollection services)
    {
        services.AddScoped<ICreateHandler, CreateHandler>();
        services.AddScoped<ICreateMeHandler, CreateMeHandler>();
        services.AddScoped<IGetAllMeDocumentsHandler, GetAllMeHandler>();
        
        services.AddScoped<IGetAllHandler, GetAllHandler>();
        services.AddScoped<IGetAllFilesHandler, GetAllFilesHandler>();
        services.AddScoped<ICreateFileHandler, CreateFileHandler>();
        services.AddScoped<IDeleteFileHandler, DeleteFileHandler>();
        
        services.AddScoped<IUpdateStateHandler, UpdateStateHandler>();
        services.AddScoped<IGetNextStateHandler, GetNextStatesHandler>();
        services.AddScoped<IGetHistoryStateMapper, GetHistoryStatesHandler>();
        
        services.AddScoped<IValidator<CreateDocumentDetailedRequest>, CreateDocumentValidator>();
        services.AddScoped<IValidator<CreateDocumentRequest>, SubmitOrUpdateDocumentValidator>();
        services.AddScoped<IValidator<DocumentFileUploadRequest>, DocumentUploadValidator>();
        services.AddScoped<IValidator<DocumentStateUpdateRequest>, DocumentUpdateStateValidator>();
    }

    public static void MapDocumentEndpoints(this IEndpointRouteBuilder app)
    {
        var group = app.MapGroup("/documents"); 
        
        group.MapCreateEndpoint();
        group.MapGetAllEndpoint();
        group.MapGetAllFilesEndpoint();
        group.MapCreateFileEndpoint();
        group.MapDeleteFileEndpoint();
        
        group.MapCreateMeEndpoint(); 
        group.MapGetAllMeDocumentsEndpoint();
        
        // State management
        group.MapUpdateStateEndpoint();
        group.MapGetNextStatesEndpoint();
        group.MapGetHistoryStateEndpoint();
    }
}
