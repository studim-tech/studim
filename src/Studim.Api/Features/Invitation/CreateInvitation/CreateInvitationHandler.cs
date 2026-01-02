using FluentValidation;
using Microsoft.EntityFrameworkCore;
using Studim.Api.Common.Result;
using Studim.Api.Infrastructure;

namespace Studim.Api.Features.Invitation.CreateInvitation;

public sealed record CreateInvitationRequest(
    string Email);

public sealed record CreateInvitationResponse(
    long Id, 
    string Email, 
    string Token, 
    DateTime ExpiresAt);

public interface ICreateInvitationHandler
{
    /// <summary>
    /// Creates a new invitation. For now just add to the database, but
    /// in future send to broker for email notification.
    /// </summary>
    Task<Result<CreateInvitationResponse>> HandleAsync(
        CreateInvitationRequest request, CancellationToken ct = default);
}

internal sealed class CreateInvitationHandler(
    IValidator<CreateInvitationRequest> validator,
    AppDbContext dbContext) : ICreateInvitationHandler
{
    //todo: THIS WILL BE CHANGED
    public async Task<Result<CreateInvitationResponse>> HandleAsync(
        CreateInvitationRequest request, CancellationToken ct = default)
    {
        var validationResult = await validator.ValidateAsync(request, ct);
        if (!validationResult.IsValid)
            return validationResult.ToError();

        var email = request.Email.ToLowerInvariant().Trim();

        // Check for existing pending invitation
        var hasPendingInvitation = await dbContext.Invitations
            .AnyAsync(i => i.Email == email && i.Status == Domain.InvitationStatus.Pending, ct);

        if (hasPendingInvitation)
            return InvitationErrors.EmailAlreadyInvited(email);

        // Check for existing student
        var hasExistingStudent = await dbContext.Students
            .AnyAsync(s => s.Email == email, ct);

        if (hasExistingStudent)
            return InvitationErrors.EmailAlreadyRegistered(email);
        
        var token = await GenerateUniqueTokenAsync(ct);
        var invitation = request.ToDomain(token);

        dbContext.Invitations.Add(invitation);
        await dbContext.SaveChangesAsync(ct);

        return invitation.ToResponse();
    }

    private async Task<string> GenerateUniqueTokenAsync(CancellationToken ct)
    {
        string token;
        bool exists;
        do
        {
            token = CreateInvitationUtils.GenerateToken();
            exists = await dbContext.Invitations
                .AnyAsync(i => i.Token == token, ct);
        } while (exists);
        return token;
    }
}
