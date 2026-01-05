namespace Studim.Api.Features.Invitation.State.Update;

public static class UpdateStateMapper
{
    public static UpdateInvitationStateResponse ToResponse(this Domain.Invitation invitation)
    {
        return new UpdateInvitationStateResponse(
            invitation.Id,
            invitation.State,
            invitation.UpdatedAt);
    }
}
