using FluentValidation;
using Studim.Api.Features.Auth;
using Studim.Api.Features.Curator.GetAll;
using Studim.Api.Features.Curator.Me.Create;
using Studim.Api.Features.Curator.Me.Get;

namespace Studim.Api.Features.Curator;

public static class CuratorExtensions
{
    public static void AddCuratorServices(this IServiceCollection services)
    {
        services.AddScoped<ICreateMeHandler, CreateMeHandler>();
        services.AddScoped<IGetMeHandler, GetMeHandler>();
        
        services.AddScoped<IGetAllHandler, GetAllHandler>();
        
        services.AddScoped<IValidator<CreateMeRequest>, CreateMeValidator>();
    }

    public static void MapCuratorEndpoints(this IEndpointRouteBuilder app)
    {
        var group = app
            .MapGroup("/curators")
            .RequireAuthorization(AuthExtensions.Policies.CuratorOnly);
        
        group.MapGetMeCuratorEndpoint();
        group.MapCreateMeEndpoint();
        group.MapGetAllEndpoint();
    }
}
