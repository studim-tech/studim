using FluentValidation;
using Studim.Api.Features.University.Address.Create;
using Studim.Api.Features.University.Address.GetAll;
using Studim.Api.Features.University.Create;
using Studim.Api.Features.University.GetAll;
using Studim.Api.Features.University.GetById;
using Studim.Api.Features.University.Specialization.Create;
using Studim.Api.Features.University.Specialization.GetAll;
using Studim.Api.Features.University.Update;

namespace Studim.Api.Features.University;

public static class UniversityExtensions
{
    public static void AddUniversityServices(this IServiceCollection services)
    {
        services.AddScoped<ICreateUniversityHandler, CreateUniversityHandler>();
        services.AddScoped<IGetAllUniversitiesHandler, GetAllUniversitiesHandler>();
        services.AddScoped<IGetByIdUniversityHandler, GetByIdUniversityHandler>();
        services.AddScoped<IUpdateUniversityHandler, UpdateUniversityHandler>();
        
        services.AddScoped<ICreateUniversityAddressHandler, CreateUniversityAddressHandler>();
        services.AddScoped<IGetAllUniversityAddressesHandler, GetAllUniversityAddressesHandler>();
        
        services.AddScoped<ICreateSpecializationHandler, CreateSpecializationHandler>();
        services.AddScoped<IGetAllSpecializationsHandler, GetAllSpecializationsHandler>();
        
        services.AddScoped<IValidator<CreateUniversityRequest>, CreateUniversityValidator>();
        services.AddScoped<IValidator<UpdateUniversityRequest>, UpdateUniversityValidator>();
        services.AddScoped<IValidator<CreateUniversityAddressRequest>, CreateUniversityAddressValidator>();
        services.AddScoped<IValidator<CreateUniversitySpecializationRequest>, CreateSpecializationValidator>();
    }

    public static void MapUniversityEndpoints(this IEndpointRouteBuilder app)
    {
        var group = app.MapGroup("/universities");
        
        group.MapCreateUniversityEndpoint();
        group.MapGetAllUniversitiesEndpoint();
        group.MapGetByIdUniversityEndpoint();
        group.MapUpdateUniversityEndpoint();
        
        group.MapCreateUniversityAddressEndpoint();
        group.MapGetAllUniversityAddressesEndpoint();
        
        group.MapCreateSpecializationEndpoint();
        group.MapGetAllSpecializationsEndpoint();
    }
}
