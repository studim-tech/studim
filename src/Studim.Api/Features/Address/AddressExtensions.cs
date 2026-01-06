using FluentValidation;
using Studim.Api.Features.Address.GetAll;
using Studim.Api.Features.Address.GetById;
using Studim.Api.Features.Address.Me.Create;
using Studim.Api.Features.Address.Me.GetAll;
using Studim.Api.Features.Address.Me.Update;
using Studim.Api.Features.Address.Update;

namespace Studim.Api.Features.Address;

public static class AddressExtensions
{
    public static void AddAddressServices(this IServiceCollection services)
    {
        // Curator handlers
        services.AddScoped<IGetByIdHandler, GetByIdHandler>();
        services.AddScoped<IGetAllHandler, GetAllHandler>();
        services.AddScoped<IUpdateAddressHandler, UpdateAddressHandler>();
        
        // Me handlers
        services.AddScoped<ICreateMeAddressHandler, CreateMeAddressHandler>();
        services.AddScoped<IGetAllMeAddressesHandler, GetAllMeAddressesHandler>();
        services.AddScoped<IUpdateMeAddressHandler, UpdateMeAddressHandler>();
        
        // Validators
        services.AddScoped<IValidator<UpdateAddressRequest>, UpdateAddressValidator>();
        services.AddScoped<IValidator<CreateMeAddressRequest>, CreateMeAddressValidator>();
        services.AddScoped<IValidator<UpdateMeAddressRequest>, UpdateMeAddressValidator>();
    }

    public static void MapAddressEndpoints(this IEndpointRouteBuilder app)
    {
        var group = app.MapGroup("/addresses");
        
        // Curator endpoints
        group.MapGetByIdEndpoint();
        group.MapGetAllEndpoint();
        group.MapUpdateAddressEndpoint();
        
        // Me endpoints (StudentOnly)
        group.MapCreateMeAddressEndpoint();
        group.MapGetAllMeAddressesEndpoint();
        group.MapUpdateMeAddressEndpoint();
    }
}