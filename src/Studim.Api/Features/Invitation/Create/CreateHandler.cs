using FluentValidation;
using Microsoft.EntityFrameworkCore;
using Studim.Api.Common.Result;
using Studim.Api.Domain;
using Studim.Api.Infrastructure;

namespace Studim.Api.Features.Invitation.Create;

public interface ICreateHandler
{
    /// <summary>
    /// Creates a new invitation.
    /// </summary>
    /// <param name="request"></param>
    /// <param name="сt"></param>
    /// <returns></returns>
    Task<Result<InvitationResponse>> HandleAsync(
        InvitationCreateRequest request, 
        CancellationToken сt);
}

internal sealed class CreateHandler(
    IValidator<InvitationCreateRequest> validator,
    AppDbContext dbContext) : ICreateHandler
{
    public async Task<Result<InvitationResponse>> HandleAsync(
        InvitationCreateRequest request, CancellationToken ct)
    {
        var validationResult = await validator.ValidateAsync(request, ct);
        if (!validationResult.IsValid)
            return validationResult.ToError();

        var email = request.Email.ToLowerInvariant().Trim();
        var hasPendingInvitation = await dbContext.Invitations
            .AnyAsync(i => i.Email == email && 
                           i.State == InvitationState.Pending, ct);
        if (hasPendingInvitation)
            return InvitationErrors.EmailAlreadyInvited(email);

        var invitation = request.ToDomain();

        dbContext.Invitations.Add(invitation);
        await dbContext.SaveChangesAsync(ct);

        return invitation.ToResponse();
    }
}
