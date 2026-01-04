namespace Studim.Api.Features.Invitation.CreateInvitation;

public static class CreateInvitationMapper
{
    public static Domain.Invitation ToDomain(
        this CreateInvitationRequest request) => Domain.Invitation.Create(
            request.Email, 
            request.Role);
    
    public static CreateInvitationResponse ToResponse(
        this Domain.Invitation invitation) => new(
            invitation.Id, 
            invitation.Email, 
            invitation.State, 
            invitation.Role,
            invitation.ExpiresAt);
}