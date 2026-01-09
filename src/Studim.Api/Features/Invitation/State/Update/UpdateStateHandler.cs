using FluentValidation;
using Microsoft.EntityFrameworkCore;
using Studim.Api.Common.Result;
using Studim.Api.Infrastructure;

namespace Studim.Api.Features.Invitation.State.Update;

public interface IUpdateStateHandler
{
    /// <summary>
    /// Updates the state of an invitation.
    /// </summary>
    /// <param name="id"></param>
    /// <param name="request"></param>
    /// <param name="ct"></param>
    /// <returns></returns>
    Task<Result<InvitationStateUpdateResponse>> HandleAsync(
        Guid id, 
        InvitationStateUpdateRequest request,
        CancellationToken ct);
}

public class UpdateStateHandler(
    IValidator<InvitationStateUpdateRequest> validator,
    AppDbContext dbContext) : IUpdateStateHandler
{
    public async Task<Result<InvitationStateUpdateResponse>> HandleAsync(
        Guid id, InvitationStateUpdateRequest request,
        CancellationToken ct)
    {
        var validationResult = await validator.ValidateAsync(request, ct);
        if (!validationResult.IsValid)
            return validationResult.ToError();
        
        var invitation = await dbContext.Invitations
            .FirstOrDefaultAsync(i => i.Id == id, ct);
        if (invitation is null)
            return InvitationErrors.NotFound(id);
    
        if(!invitation.ChangeState(request.State))
            return InvitationErrors.InvalidStateTransition(id, invitation.State, request.State);
        
        await dbContext.SaveChangesAsync(ct);

        return invitation.ToStateUpdateResponse();
    }
}
