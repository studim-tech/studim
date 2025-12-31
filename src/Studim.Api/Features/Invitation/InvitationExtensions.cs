using Studim.Api.Features.Invitation.Create;

namespace Studim.Api.Features.Invitation;

public static class InvitationExtensions
{
    public static void AddInvitationServices(this IServiceCollection services)
    {
        services.AddScoped<ICreateInvitationHandler, CreateInvitationHandler>();
    }

    public static void MapInvitationEndpoints(this IEndpointRouteBuilder app)
    {
        var group = app.MapGroup("/invitations");
        
        group.MapCreateInvitationEndpoint();
    }
}
