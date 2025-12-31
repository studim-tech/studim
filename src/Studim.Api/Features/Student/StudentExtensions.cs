using Studim.Api.Features.Student.Create;
using Studim.Api.Features.Student.Get;
using Studim.Api.Features.Student.GetStatus;
using Studim.Api.Features.Student.Update;
using Studim.Api.Features.Student.UpdateStatus;

namespace Studim.Api.Features.Student;

public static class StudentExtensions
{
    public static void AddStudentServices(this IServiceCollection services)
    {
        services.AddScoped<ICreateStudentHandler, CreateStudentHandler>();
        services.AddScoped<IGetStudentHandler, GetStudentHandler>();
        services.AddScoped<IUpdateStudentHandler, UpdateStudentHandler>();
        services.AddScoped<IUpdateStatusHandler, UpdateStudentStatusHandler>();
        services.AddScoped<IGetStatusHandler, GetStudentStatusHandler>();
    }

    public static void MapStudentEndpoints(this IEndpointRouteBuilder app)
    {
        var group = app.MapGroup("/students");
        
        group.MapCreateStudentEndpoint();
        group.MapGetStudentEndpoints();
        group.MapUpdateStudentEndpoint();
        group.MapUpdateStatusEndpoint();
        group.MapGetStatusHistoryEndpoint();
    }
}
