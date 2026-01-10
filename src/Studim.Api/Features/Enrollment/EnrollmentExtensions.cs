using FluentValidation;
using Studim.Api.Features.Enrollment.GetAll;
using Studim.Api.Features.Enrollment.GetById;
using Studim.Api.Features.Enrollment.Me.Create;
using Studim.Api.Features.Enrollment.Me.Get;
using Studim.Api.Features.Enrollment.Status.GetHistory;
using Studim.Api.Features.Enrollment.Status.GetNext;
using Studim.Api.Features.Enrollment.Status.Update;
using Studim.Api.Features.Enrollment.Update;

namespace Studim.Api.Features.Enrollment;

public static class EnrollmentExtensions
{
    public static void AddEnrollmentServices(this IServiceCollection services)
    {
        services.AddScoped<IGetByIdHandler, GetByIdHandler>();
        services.AddScoped<IGetAllHandler, GetAllHandler>();
        services.AddScoped<IUpdateHandler, UpdateHandler>();
        services.AddScoped<IUpdateStatusHandler, UpdateStatusHandler>();
        services.AddScoped<IGetNextStatesHandler, GetNextStatesHandler>();
        services.AddScoped<IGetHistoryHandler, GetHistoryHandler>();
        
        services.AddScoped<IGetMeHandler, GetMeHandler>();
        services.AddScoped<ICreateMeHandler, CreateMeHandler>();
        
        services.AddScoped<IValidator<EnrollmentCreateRequest>, CreateEnrollmentValidator>();
        services.AddScoped<IValidator<EnrollmentUpdateRequest>, UpdateEnrollmentValidator>();
        services.AddScoped<IValidator<EnrollmentStatusUpdateRequest>, UpdateEnrollmentStatusValidator>();
    }

    public static void MapEnrollmentEndpoints(this IEndpointRouteBuilder app)
    {
        var group = app.MapGroup("/enrollments");
        
        group.MapGetByIdEndpoint();
        group.MapGetAllEndpoint();
        group.MapUpdateEndpoint();
        group.MapUpdateStatusEndpoint();
        group.MapGetNextStatesEndpoint();
        group.MapGetHistoryStatesEndpoint();

        group.MapCreateMeEnrollmentEndpoint();
        group.MapGetMeEnrollmentEndpoint();
    }
}
