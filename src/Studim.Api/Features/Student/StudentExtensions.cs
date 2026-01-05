using FluentValidation;
using Studim.Api.Features.Auth;
using Studim.Api.Features.Student.CreateStudent;
using Studim.Api.Features.Student.GetAllStudents;
using Studim.Api.Features.Student.GetDocuments;
using Studim.Api.Features.Student.GetStatus;
using Studim.Api.Features.Student.GetStudent;
using Studim.Api.Features.Student.UpdateStatus;
using Studim.Api.Features.Student.UpdateStudent;
using Studim.Api.Features.Student.UploadDocument;

namespace Studim.Api.Features.Student;

public static class StudentExtensions
{
    public static void AddStudentServices(this IServiceCollection services)
    {
        services.AddScoped<ICreateStudentHandler, CreateStudentHandler>();
        services.AddScoped<IGetStudentHandler, GetStudentHandler>();
        services.AddScoped<IGetAllStudentsHandler, GetAllStudentsHandler>();
        services.AddScoped<IUpdateStudentHandler, UpdateStudentHandler>();
        services.AddScoped<IUpdateStatusHandler, UpdateStudentStatusHandler>();
        services.AddScoped<IGetStatusHandler, GetStudentStatusHandler>();
        services.AddScoped<IGetStudentDocumentsHandler, GetStudentDocumentsHandler>();
        services.AddScoped<IUploadStudentDocumentHandler, UploadStudentDocumentHandler>();
        
        services.AddScoped<IValidator<CreateStudentRequest>, CreateStudentValidator>();
        services.AddScoped<IValidator<UpdateStudentRequest>, UpdateStudentValidator>();
        services.AddScoped<IValidator<UpdateStudentStatusRequest>, UpdateStudentStatusValidator>();
        
        services.AddScoped<IValidator<IFormFileCollection>, UploadStudentDocumentValidator>();
    }

    public static void MapStudentEndpoints(this IEndpointRouteBuilder app)
    {
        var group = app
            .MapGroup("/students")
            .WithTags("Students")
            .RequireAuthorization(AuthExtensions.Policies.CuratorOrStudent);

        group.MapCreateStudentEndpoint();
        group.MapGetStudentEndpoints();
        group.MapGetAllStudentsEndpoints();
        group.MapUpdateStudentEndpoint();
        group.MapUpdateStatusEndpoint();
        group.MapGetStatusHistoryEndpoint();
        group.MapGetStudentDocumentsEndpoints();
        group.MapUploadStudentDocumentEndpoints();
    }
}
