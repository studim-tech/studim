using FluentValidation;
using Studim.Api.Features.Address.GetAll;
using Studim.Api.Features.Address.Me.Create;
using Studim.Api.Features.Address.Me.GetAll;
using Studim.Api.Features.Address.Me.Update;
using Studim.Api.Features.Student.Address.GetById;

namespace Studim.Api.Features.Address;

public static class AddressExtensions
{
    public static void AddAddressServices(this IServiceCollection services)
    {
        services.AddScoped<IGetByIdHandler, GetByIdAddressHandler>();
        services.AddScoped<IGetAllHandler, GetAllHandler>();
        
        services.AddScoped<ICreateMeAddressHandler, CreateMeAddressHandler>();
        services.AddScoped<IGetAllMeAddressesHandler, GetAllMeAddressesHandler>();
        services.AddScoped<IUpdateMeAddressHandler, UpdateMeAddressHandler>();
        
        services.AddScoped<IValidator<AddressCreateRequest>,CreateMeAddressValidator>();
        services.AddScoped<IValidator<AddressUpdateRequest>,UpdateAddressValidator>();
    }

    public static void MapAddressEndpoints(this IEndpointRouteBuilder app)
    {
        var group = app.MapGroup("/addresses");
        
        group.MapGetByIdEndpoint();
        group.MapGetAllEndpoint();
        
        group.MapCreateMeAddressEndpoint();
        group.MapGetAllMeAddressesEndpoint();
        group.MapUpdateMeAddressEndpoint();
    }
}