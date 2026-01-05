namespace Studim.Api.Features.Invitation.GetAll;

public static class GetAllMapper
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
