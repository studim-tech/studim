using FluentValidation;

using Studim.Api.Features.Student.Address.Create;
using Studim.Api.Features.Student.Address.GetAll;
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
        
        services.AddScoped<ICreateEnrollmentHandler, CreateEnrollmentHandler>();
        services.AddScoped<IGetAllEnrollmentsHandler, GetAllEnrollmentsHandler>();
        
        services.AddScoped<IValidator<CreateRequest>, CreateMeValidator>();
        services.AddScoped<IValidator<UpdateRequest>, UpdateStatusValidator>();
        services.AddScoped<IValidator<UpdateStudentRequest>, UpdateValidator>();
        services.AddScoped<IValidator<UpdateMeStudentRequest>, UpdateMeValidator>();
        services.AddScoped<IValidator<CreateStudentAddressRequest>, CreateAddressValidator>();
        services.AddScoped<IValidator<CreateStudentEnrollmentRequest>, CreateEnrollmentValidator>();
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
        
        group.MapCreateEnrollmentEndpoint();
        group.MapGetAllEnrollmentsEndpoint();
        
        group.MapUpdateStatusEndpoint();
        group.MapGetNextStatesEndpoint();
        group.MapGetHistoryStatesEndpoint();
    }
}
