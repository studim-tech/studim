using Studim.Api.Features.Student.Create;
using Studim.Api.Features.Student.Get;
using Studim.Api.Features.Student.StatusGet;
using Studim.Api.Features.Student.StatusUpdate;
using Studim.Api.Features.Student.Update;

namespace Studim.Api.Features.Student;

public static class StudentExtensions
{
    public static void AddStudentServices(this IServiceCollection services)
    {
        services.AddScoped<ICreateStudentHandler, CreateStudentHandler>();
        services.AddScoped<IGetStudentHandler, GetStudentHandler>();
        services.AddScoped<IUpdateStudentHandler, UpdateStudentHandler>();
        services.AddScoped<IUpdateStatusHandler, UpdateStudentStatusHandler>();
        services.AddScoped<IGetStatusHistoryHandler, GetStudentStatusHistoryHandler>();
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
