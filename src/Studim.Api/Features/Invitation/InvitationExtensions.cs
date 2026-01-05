using FluentValidation;
using Studim.Api.Features.Invitation.CreateInvitation;
using Studim.Api.Features.Invitation.GetAllInvitations;
using Studim.Api.Features.Invitation.UpdateState;

namespace Studim.Api.Features.Invitation;

public static class InvitationExtensions
{
    public static void AddInvitationServices(this IServiceCollection services)
    {
        services.AddScoped<ICreateInvitationHandler, CreateInvitationHandler>();
        services.AddScoped<IGetAllInvitationsHandler, GetAllInvitationsHandler>();
        services.AddScoped<IUpdateInvitationStateHandler, UpdateInvitationStateHandler>();
        
        services.AddScoped<IValidator<CreateInvitationRequest>, CreateInvitationValidator>();
    }

    public static void MapInvitationEndpoints(this IEndpointRouteBuilder app)
    {
        var group = app
            .MapGroup("/invitations")
            .WithTags("Invitations");
            // .RequireAuthorization(); // temporarily open for testing
        
        group.MapCreateInvitationEndpoint();
        group.MapGetAllInvitationsEndpoint();
        group.MapUpdateInvitationStateEndpoint();
    }
}
