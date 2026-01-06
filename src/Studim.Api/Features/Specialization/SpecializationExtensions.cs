using FluentValidation;
using Studim.Api.Features.Specialization.GetById;
using Studim.Api.Features.Specialization.Update;

namespace Studim.Api.Features.Specialization;

public static class SpecializationExtensions
{
    public static void AddSpecializationServices(this IServiceCollection services)
    {
        services.AddScoped<IGetByIdHandler, GetByIdHandler>();
        services.AddScoped<IUpdateHandler, UpdateHandler>();
        
        services.AddScoped<IValidator<UpdateSpecializationRequest>, UpdateValidator>();
    }

    public static void MapSpecializationEndpoints(this IEndpointRouteBuilder app)
    {
        var group = app.MapGroup("/specializations");
        
        group.MapGetByIdEndpoint();
        group.MapUpdateEndpoint();
    }
}
