using FluentValidation;
using Microsoft.EntityFrameworkCore;
using Studim.Api.Common.Result;
using Studim.Api.Domain;
using Studim.Api.Infrastructure;

namespace Studim.Api.Features.Invitation.Create;

public sealed record CreateInvitationRequest(
    string Email, 
    UserRole Role);

public sealed record CreateInvitationResponse(
    long Id, 
    string Email, 
    InvitationState State, 
    UserRole Role,
    DateTime ExpiresAt);

public interface ICreateHandler
{
    /// <summary>
    /// Creates a new invitation.
    /// </summary>
    /// <param name="request"></param>
    /// <param name="сt"></param>
    /// <returns></returns>
    Task<Result<CreateInvitationResponse>> HandleAsync(
        CreateInvitationRequest request, 
        CancellationToken сt);
}

internal sealed class CreateHandler(
    IValidator<CreateInvitationRequest> validator,
    AppDbContext dbContext) : ICreateHandler
{
    public async Task<Result<CreateInvitationResponse>> HandleAsync(
        CreateInvitationRequest request, CancellationToken ct)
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
