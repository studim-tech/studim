using FluentValidation;
using Studim.Api.Features.Curator.GetAll;
using Studim.Api.Features.Curator.Me.Create;
using Studim.Api.Features.Curator.Me.Get;
using Studim.Api.Features.Curator.Me.Update;

namespace Studim.Api.Features.Curator;

public static class CuratorExtensions
{
    public static void AddCuratorServices(this IServiceCollection services)
    {
        services.AddScoped<ICreateMeHandler, CreateMeHandler>();
        services.AddScoped<IGetMeHandler, GetMeHandler>();
        services.AddScoped<IUpdateMeHandler, UpdateMeHandler>();
        
        services.AddScoped<IGetAllHandler, GetAllHandler>();

        services.AddScoped<IValidator<CreateMeRequest>, CreateMeValidator>();
        services.AddScoped<IValidator<UpdateMeRequest>, UpdateMeValidator>();
    }

    public static void MapCuratorEndpoints(this IEndpointRouteBuilder app)
    {
        var group = app.MapGroup("/curators");
        
        group.MapGetMeCuratorEndpoint();
        group.MapCreateMeEndpoint();
        group.MapGetAllEndpoint();
        group.MapUpdateMeEndpoint();
    }
}
