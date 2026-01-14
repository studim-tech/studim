using FluentValidation;
using Microsoft.EntityFrameworkCore;
using Studim.Api.Common.Messaging.Events;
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
        dbContext.OutboxMessages.Add(
            OutboxMessage.Create(
                routingKey: OutboxMessage.RoutingKeys.EmailSendRequested,
                content: new EmailSendRequestedEvent(
                    Email: invitation.Email,
                    Data: new Dictionary<string, string>
                    {
                        { "InvitationId", invitation.Id.ToString() },
                        
                        // Link we don't need because we handle it during login, we validate invitation by email there
                        // { "Link", $"https://studim.example.com/invitations/accept?token={invitation.Token}" }
                    },
                    Type: nameof(Domain.Invitation),
                    
                    // For now it fixed tenant id, in future we can extend invitation with tenant info
                    TenantId: "fixed_service_tenant_1",
                    OccurredAt: DateTime.UtcNow),
                type: nameof(EmailSendRequestedEvent)));
        
        await dbContext.SaveChangesAsync(ct);
        return invitation.ToResponse();
    }
}
