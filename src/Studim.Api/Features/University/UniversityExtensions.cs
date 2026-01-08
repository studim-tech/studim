using FluentValidation;

using Studim.Api.Features.University.Address.Create;
using Studim.Api.Features.University.Address.GetAll;
using Studim.Api.Features.University.Create;
using Studim.Api.Features.University.GetAll;
using Studim.Api.Features.University.GetById;
using Studim.Api.Features.University.Specialization.Create;
using Studim.Api.Features.University.Specialization.GetAll;
using Studim.Api.Features.University.Specialization.GetById;
using Studim.Api.Features.University.Specialization.Update;
using Studim.Api.Features.University.Update;
using IGetByIdHandler = Studim.Api.Features.University.GetById.IGetByIdHandler;

namespace Studim.Api.Features.University;

public static class UniversityExtensions
{
    public static void AddUniversityServices(this IServiceCollection services)
    {
        services.AddScoped<ICreateHandler, CreateHandler>();
        services.AddScoped<IGetAllUniversitiesHandler, GetAllHandler>();
        services.AddScoped<IGetByIdHandler, GetByIdHandler>();
        services.AddScoped<IUpdateUniversityHandler, UpdateHandler>();
        
        services.AddScoped<ICreateUniversityAddressHandler, CreateAddressHandler>();
        services.AddScoped<IGetAllUniversityAddressesHandler, GetAllAddressesHandler>();
        
        services.AddScoped<ICreateSpecializationHandler, CreateSpecializationHandler>();
        services.AddScoped<IGetAllSpecializationsHandler, GetAllSpecializationsHandler>();
        services.AddScoped<IGetByIdSpecializationHandler, GetByIdSpecializationHandler>();
        services.AddScoped<IUpdateSpecializationHandler, UpdateSpecializationHandler>();
        
        services.AddScoped<IValidator<UniversityCreateRequest>, CreateValidator>();
        services.AddScoped<IValidator<UniversityUpdateRequest>, UpdateValidator>();
        services.AddScoped<IValidator<CreateUniversityAddressRequest>, CreateAddressValidator>();
        services.AddScoped<IValidator<CreateUniversitySpecializationRequest>, CreateSpecializationValidator>();
        services.AddScoped<IValidator<UpdateSpecializationRequest>, UpdateSpecializationValidator>();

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
        
        group.MapGetByIdSpecializationEndpoint();
        group.MapUpdateSpecializationEndpoint();
        group.MapCreateSpecializationEndpoint();
        group.MapGetAllSpecializationsEndpoint();
    }
}
