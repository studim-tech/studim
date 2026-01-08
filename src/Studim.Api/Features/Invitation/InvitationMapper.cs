namespace Studim.Api.Features.Invitation;

public static class InvitationMapper
{
    public static Domain.Invitation ToDomain(this InvitationCreateRequest request)
        => Domain.Invitation.Create(
            request.Email,
            request.Role);

    public static InvitationResponse ToResponse(this Domain.Invitation invitation)
        => new(
            invitation.Id,
            invitation.Email,
            invitation.State,
            invitation.Role,
            invitation.ExpiresAt);

    public static InvitationListItem ToListItem(this Domain.Invitation invitation)
        => new(
            invitation.Id,
            invitation.Email,
            invitation.State,
            invitation.Role,
            invitation.ExpiresAt,
            invitation.CreatedAt,
            invitation.UpdatedAt);

    public static InvitationStateUpdateResponse ToStateUpdateResponse(this Domain.Invitation invitation)
        => new(
            invitation.Id,
            invitation.State,
            invitation.UpdatedAt);
}
