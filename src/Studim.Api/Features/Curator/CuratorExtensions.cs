using FluentValidation;
using Studim.Api.Features.Auth;
using Studim.Api.Features.Curator.CreateCurator;
using Studim.Api.Features.Curator.GetAllCurators;

namespace Studim.Api.Features.Curator;

public static class CuratorExtensions
{
    public static void AddCuratorServices(this IServiceCollection services)
    {
        services.AddScoped<ICreateCuratorHandler, CreateCuratorHandler>();
        services.AddScoped<IGetAllCuratorsHandler, GetAllCuratorsHandler>();
        
        services.AddScoped<IValidator<CreateCuratorRequest>, CreateCuratorValidator>();
    }

    public static void MapCuratorEndpoints(this IEndpointRouteBuilder app)
    {
        var group = app
            .MapGroup("/curators")
            .WithTags("Curators")
            .RequireAuthorization(AuthExtensions.Policies.CuratorOnly);
        
        group.MapCreateCuratorEndpoint();
        group.MapGetAllCuratorsEndpoints();
    }
}
