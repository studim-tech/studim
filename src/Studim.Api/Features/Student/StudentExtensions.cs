using FluentValidation;
using Studim.Api.Features.Auth;
using Studim.Api.Features.Student.GetAll;
using Studim.Api.Features.Student.GetById;
using Studim.Api.Features.Student.Me.Create;
using Studim.Api.Features.Student.Me.Get;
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
        
        services.AddScoped<ICreateMeHandler, CreateMeHandler>();
        services.AddScoped<IGetMeHandler, GetMeMeHandler>();
        services.AddScoped<IUpdateHandler, UpdateHandler>();
        
        services.AddScoped<IUpdateStatusHandler, UpdateStatusHandler>();
        services.AddScoped<IGetNextStatesHandler, GetNextStatesHandler>();
        services.AddScoped<IGetHistoryHandler, GetHistoryHandler>();
        
        services.AddScoped<IValidator<CreateRequest>, CreateMeValidator>();
        services.AddScoped<IValidator<UpdateRequest>, UpdateStatusValidator>();
        services.AddScoped<IValidator<UpdateStudentRequest>, UpdateValidator>();
    }

    public static void MapStudentEndpoints(this IEndpointRouteBuilder app)
    {
        var group = app
            .MapGroup("/students")
            .RequireAuthorization(AuthExtensions.Policies.CuratorOrStudent);

        group.MapCreateMeEndpoint();
        group.MapGetMeEndpoint();
        
        group.MapGetByIdEndpoint();
        group.MapGetAllEndpoints();
        
        group.MapUpdateEndpoint();
        group.MapUpdateStatusEndpoint();
        group.MapGetNextStatesEndpoint();
        group.MapGetHistoryStatesEndpoint();
    }
}
