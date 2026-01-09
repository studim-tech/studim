using FluentValidation;

using Studim.Api.Features.Invitation.Create;
using Studim.Api.Features.Invitation.GetAll;
using Studim.Api.Features.Invitation.State.Update;

namespace Studim.Api.Features.Invitation;

public static class InvitationExtensions
{
    public static void AddInvitationServices(this IServiceCollection services)
    {
        services.AddScoped<ICreateHandler, CreateHandler>();
        services.AddScoped<IGetAllHandler, GetAllHandler>();
        
        services.AddScoped<IUpdateStateHandler, UpdateStateHandler>();
        
        services.AddScoped<IValidator<InvitationCreateRequest>, InvitationCreateValidator>();
        services.AddScoped<IValidator<InvitationStateUpdateRequest>, InvitationStateUpdateValidator>();
    }

    public static void MapInvitationEndpoints(this IEndpointRouteBuilder app)
    {
        var group = app.MapGroup("/invitations");
        
        group.MapGetAllEndpoint();
        group.MapCreateInvitationEndpoint();
        group.MapUpdateStateEndpoint();
    }
}
