namespace Studim.Api.Features.Invitation.CreateInvitation;

public static class CreateInvitationMapper
{
    public static Domain.Invitation ToDomain(this CreateInvitationRequest request, string token) =>
        Domain.Invitation.Create(request.Email, token);
    
    public static CreateInvitationResponse ToResponse(this Domain.Invitation invitation) =>
        new(invitation.Id, invitation.Email, invitation.Token, invitation.ExpiresAt);
}