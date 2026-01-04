namespace Studim.Api.Features.Invitation.GetAllInvitations;

public static class GetAllInvitationsMapper
{
    public static GetAllInvitationsResponse ToGetAllInvitationsResponse(
        this Domain.Invitation invitation) => new(
            invitation.Id,
            invitation.Email,
            invitation.State,
            invitation.Role,
            invitation.ExpiresAt,
            invitation.CreatedAt,
            invitation.UpdatedAt);
}
