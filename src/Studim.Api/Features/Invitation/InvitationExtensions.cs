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
        
        services.AddScoped<IValidator<CreateInvitationRequest>, CreateValidator>();
        services.AddScoped<IValidator<UpdateInvitationStateRequest>, UpdateStateValidator>();
    }

    public static void MapInvitationEndpoints(this IEndpointRouteBuilder app)
    {
        var group = app
            .MapGroup("/invitations");
        
        group.MapCreateInvitationEndpoint();
        group.MapGetAllEndpoint();
        group.MapUpdateStateEndpoint();
    }
}
