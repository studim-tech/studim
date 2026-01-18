using FluentValidation;
using Studim.Api.Features.Contact.Me.Create;
using Studim.Api.Features.Contact.Me.GetAll;
using Studim.Api.Features.Contact.Me.Update;
using Studim.Api.Features.Student.Address.Create;
using Studim.Api.Features.Student.Address.GetAll;
using Studim.Api.Features.Student.Address.GetById;
using Studim.Api.Features.Student.Address.Update;
using Studim.Api.Features.Student.Contact.Create;
using Studim.Api.Features.Student.Contact.GetAll;
using Studim.Api.Features.Student.Contact.GetById;
using Studim.Api.Features.Student.Contact.Update;
using Studim.Api.Features.Student.Documents.GetAll;
using Studim.Api.Features.Student.Documents.Upload;
using Studim.Api.Features.Student.Enrollment.Create;
using Studim.Api.Features.Student.Enrollment.GetAll;
using Studim.Api.Features.Student.GetAll;
using Studim.Api.Features.Student.GetById;
using Studim.Api.Features.Student.Me.Create;
using Studim.Api.Features.Student.Me.Get;
using Studim.Api.Features.Student.Me.Status.GetHistory;
using Studim.Api.Features.Student.Me.Status.GetNext;
using Studim.Api.Features.Student.Me.Update;
using Studim.Api.Features.Student.Status.GetHistory;
using Studim.Api.Features.Student.Status.GetNext;
using Studim.Api.Features.Student.Status.Update;
using Studim.Api.Features.Student.Update;

namespace Studim.Api.Features.Student;

public static class StudentExtensions
{
    public static void AddStudentServices(this IServiceCollection services)
    {
        services.AddScoped<IGetAllHandler, GetAllHandler>();
        services.AddScoped<IGetByIdHandler, GetByIdHandler>();
        services.AddScoped<IUpdateMeHandler, UpdateMeHandler>();
        
        services.AddScoped<ICreateMeHandler, CreateMeHandler>();
        services.AddScoped<IGetMeHandler, GetMeMeHandler>();
        services.AddScoped<IUpdateHandler, UpdateHandler>();
        
        services.AddScoped<IUpdateStatusHandler, UpdateStatusHandler>();
        services.AddScoped<IGetNextStatesHandler, GetNextStatesHandler>();
        services.AddScoped<IGetHistoryHandler, GetHistoryHandler>();
        
        services.AddScoped<IGetMeNextStatesHandler, GetMeNextStatesHandler>();
        services.AddScoped<IGetMeHistoryHandler, GetMeHistoryHandler>();
        
        services.AddScoped<ICreateAddressHandler, CreateAddressHandler>();
        services.AddScoped<IGetAllAddressesHandler, GetAllAddressesHandler>();
        services.AddScoped<IUpdateAddressHandler, UpdateAddressHandler>();
        services.AddScoped<IGetByIdAddressHandler, GetByIdAddressHandler>();

        services.AddScoped<ICreateContactHandler, CreateContactHandler>();
        services.AddScoped<IGetAllContactsHandler, GetAllContactsHandler>();
        services.AddScoped<IGetByIdContactHandler, GetByIdContactHandler>();
        services.AddScoped<IUpdateContactHandler, UpdateContactHandler>();
        
        services.AddScoped<ICreateEnrollmentHandler, CreateEnrollmentHandler>();
        services.AddScoped<IGetAllEnrollmentsHandler, GetAllEnrollmentsHandler>();
        
        services.AddScoped<IGetAllDocumentsHandler, GetAllDocumentsHandler>();
        services.AddScoped<IUploadDocumentsHandler, UploadDocumentsHandler>();
        
        services.AddScoped<IValidator<StudentCreateRequest>, StudentCreateValidator>();
        services.AddScoped<IValidator<StudentUpdateRequest>, StudentUpdateValidator>();
        services.AddScoped<IValidator<StudentStatusUpdateRequest>, StudentStatusUpdateValidator>();
    }

    public static void MapStudentEndpoints(this IEndpointRouteBuilder app)
    {
        var group = app.MapGroup("/students");

        group.MapCreateMeEndpoint();
        group.MapGetMeEndpoint();
        group.MapUpdateMeEndpoint();
        group.MapGetMeNextStatesEndpoint();
        group.MapGetMeHistoryStatesEndpoint(); 
        
        group.MapGetByIdEndpoint();
        group.MapGetAllEndpoints();
        group.MapUpdateEndpoint();
        
        group.MapCreateAddressEndpoint();
        group.MapGetAllAddressesEndpoint();
        group.MapUpdateAddressEndpoint();
        group.MapGetByIdAddressEndpoint();
        
        group.MapCreateContactEndpoint();
        group.MapGetAllContactsEndpoint();
        group.MapGetByIdContactEndpoint();
        group.MapUpdateContactEndpoint();
        
        group.MapCreateEnrollmentEndpoint();
        group.MapGetAllEnrollmentsEndpoint();
        
        group.MapGetAllDocumentsEndpoint();
        group.MapUploadDocumentsEndpoint();
        
        group.MapUpdateStatusEndpoint();
        group.MapGetNextStatesEndpoint();
        group.MapGetHistoryStatesEndpoint();
    }
}
