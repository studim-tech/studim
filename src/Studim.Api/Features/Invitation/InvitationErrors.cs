using Studim.Api.Common.Result;

namespace Studim.Api.Features.Invitation;

public static class InvitationErrors
{
    public static Error NotFound(Guid id) 
        => Error.NotFound($"Invitation with ID '{id}' was not found.");
    
    public static Error EmailAlreadyInvited(string email) 
        => Error.Conflict($"Email '{email}' already has a pending invitation.");
    
    public static Error InvalidStateTransition(Guid id, Domain.InvitationState from, Domain.InvitationState to) 
        => Error.Validation($"Cannot transition invitation '{id}' from '{from}' to '{to}'.");
}