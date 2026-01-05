using FluentValidation;
using Microsoft.EntityFrameworkCore;
using Studim.Api.Common.Result;
using Studim.Api.Domain;
using Studim.Api.Infrastructure;

namespace Studim.Api.Features.Invitation.State.Update;

public record UpdateInvitationStateRequest(
    InvitationState State);

public record UpdateInvitationStateResponse(
    long Id,
    InvitationState State,
    DateTime? UpdatedAt);

public interface IUpdateStateHandler
{
    /// <summary>
    /// Updates the state of an invitation.
    /// </summary>
    /// <param name="id"></param>
    /// <param name="request"></param>
    /// <param name="ct"></param>
    /// <returns></returns>
    Task<Result<UpdateInvitationStateResponse>> HandleAsync(
        long id, 
        UpdateInvitationStateRequest request,
        CancellationToken ct);
}

public class UpdateStateHandler(
    IValidator<UpdateInvitationStateRequest> validator,
    AppDbContext dbContext) : IUpdateStateHandler
{
    public async Task<Result<UpdateInvitationStateResponse>> HandleAsync(
        long id, UpdateInvitationStateRequest request,
        CancellationToken ct)
    {
        var validationResult = await validator.ValidateAsync(request, ct);
        if (!validationResult.IsValid)
            return validationResult.ToError();
        
        var invitation = await dbContext.Invitations
            .FirstOrDefaultAsync(i => i.Id == id, ct);
        if (invitation is null)
            return InvitationErrors.NotFound(id);
    
        invitation.ChangeState(request.State);
        await dbContext.SaveChangesAsync(ct);

        return invitation.ToResponse();
    }
}
