namespace Studim.Api.Features.Invitation.UpdateState;

public static class UpdateInvitationStateMapper
{
    public static UpdateInvitationStateResponse ToResponse(this Domain.Invitation invitation)
    {
        return new UpdateInvitationStateResponse(
            invitation.Id,
            invitation.State,
            invitation.UpdatedAt);
    }
}
