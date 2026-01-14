using FluentValidation;

using Studim.Api.Features.Document.Download;
using Studim.Api.Features.Document.GetAll;
using Studim.Api.Features.Document.Me.Types.GetAll;
using Studim.Api.Features.Document.Me.Types.GetById;
using Studim.Api.Features.Document.Me.Types.Upload;
using Studim.Api.Features.Document.Me.Upload;
using Studim.Api.Features.Document.State.GetHistory;
using Studim.Api.Features.Document.State.GetNext;
using Studim.Api.Features.Document.State.Update;
using Studim.Api.Features.Document.Type.Create;
using Studim.Api.Features.Document.Type.GetAll;
using Studim.Api.Features.Document.Type.GetById;
using Studim.Api.Features.Document.Type.Update;

namespace Studim.Api.Features.Document;

public static class DocumentExtensions
{
    public static void AddDocumentServices(this IServiceCollection services)
    {
        services.AddScoped<IGetAllHandler, GetAllHandler>();
        services.AddScoped<IUploadHandler, UploadDocumentForTypeHandler>();
        services.AddScoped<IDownloadHandler, DownloadHandler>();
        
        services.AddScoped<IUpdateStateHandler, UpdateStateHandler>();
        services.AddScoped<IGetNextStateHandler, GetNextStatesHandler>();
        services.AddScoped<IGetHistoryStateMapper, GetHistoryStatesHandler>();

        services.AddScoped<IGetByIdTypeHandler, GetByIdTypeHandler>();
        services.AddScoped<IUpdateTypeHandler, UpdateTypeHandler>();
        services.AddScoped<IGetAllTypesHandler, GetAllTypesHandler>();
        services.AddScoped<ICreateTypeHandler, CreateTypeHandler>();
        services.AddScoped<IGetAllTypesMeHandler, GetAllTypesMeHandler>();
        services.AddScoped<IGetByIdTypeMeHandler, GetByIdTypeMeHandler>();

        services.AddScoped<IValidator<DocumentTypeCreateRequest>, DocumentTypeCreateValidator>();
        services.AddScoped<IValidator<DocumentTypeUpdateRequest>, DocumentTypeUpdateValidator>();
        
        services.AddScoped<IValidator<DocumentUploadRequest>, DocumentUploadValidator>();
        services.AddScoped<IValidator<DocumentStateUpdateRequest>, DocumentUpdateStateValidator>();
    }

    public static void MapDocumentEndpoints(this IEndpointRouteBuilder app)
    {
        var group = app.MapGroup("/documents");
    
        group.MapUploadTypesMeEndpoint();
        group.MapGetAllTypesMeEndpoint();
        group.MapGetByIdTypeMeEndpoint();
        
        group.MapGetAllEndpoint();
        group.MapDownloadEndpoint();
        
        group.MapGetByIdTypeEndpoint();
        group.MapCreateTypeEndpoint();
        group.MapUpdateTypeEndpoint();
        group.MapGetAllTypesEndpoint();

        group.MapUpdateStateEndpoint();
        group.MapGetNextStatesEndpoint();
        group.MapGetHistoryStateEndpoint();
    }
}
