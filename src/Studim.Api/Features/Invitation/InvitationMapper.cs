using Studim.Api.Features.Invitation.Create;

namespace Studim.Api.Features.Invitation;

public static class InvitationMapper
{
    public static Domain.Invitation ToDomain(this CreateInvitationRequest request, string token) =>
        Domain.Invitation.Create(request.Email, token);
    
    public static CreateInvitationResponse ToResponse(this Domain.Invitation invitation) =>
        new(invitation.Id, invitation.Email, invitation.Token, invitation.ExpiresAt);
}