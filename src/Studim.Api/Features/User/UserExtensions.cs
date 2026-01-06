using Studim.Api.Features.User.Me.Get;

namespace Studim.Api.Features.User;

public static class UserExtensions
{
    public static void AddUserServices(this IServiceCollection services)
    {
        services.AddScoped<IGetMeHandler, GetMeHandler>();
    }
    
    public static void MapUserEndpoints(this IEndpointRouteBuilder app)
    {
        var group = app.MapGroup("/users");
        
        group.MapGetMeEndpoint();
    }
}