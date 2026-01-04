using Microsoft.EntityFrameworkCore;
using Studim.Api.Common.Result;
using Studim.Api.Domain;
using Studim.Api.Infrastructure;

namespace Studim.Api.Features.Invitation.UpdateState;

public record UpdateInvitationStateRequest(
    InvitationState State);

public record UpdateInvitationStateResponse(
    long Id,
    InvitationState State,
    DateTime? UpdatedAt);

public interface IUpdateInvitationStateHandler
{
    /// <summary>
    /// Updates the state of an invitation.
    /// </summary>
    Task<Result<UpdateInvitationStateResponse>> HandleAsync(
        long id, UpdateInvitationStateRequest request,
        CancellationToken ct);
}

public class UpdateInvitationStateHandler(AppDbContext dbContext) : IUpdateInvitationStateHandler
{
    public async Task<Result<UpdateInvitationStateResponse>> HandleAsync(
        long id, UpdateInvitationStateRequest request,
        CancellationToken ct)
    {
        var invitation = await dbContext.Invitations
            .FirstOrDefaultAsync(i => i.Id == id, ct);
        if (invitation is null)
            return InvitationErrors.NotFound(id);
    
        invitation.ChangeState(request.State);
        await dbContext.SaveChangesAsync(ct);

        return invitation.ToResponse();
    }
}
