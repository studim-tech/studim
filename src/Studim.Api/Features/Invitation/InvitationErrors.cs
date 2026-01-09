using Studim.Api.Common.Result;

namespace Studim.Api.Features.Invitation;

public static class InvitationErrors
{
    public static Error NotFound(Guid id) 
        => Error.NotFound($"Invitation with ID '{id}' was not found.");
    
    public static Error InvalidState()
        => Error.Validation("Invalid invitation state.");
    public static Error EmailAlreadyInvited(string email) 
        => Error.Conflict($"Email '{email}' already has a pending invitation.");
    
    public static Error EmailAlreadyRegistered(string email) 
        => Error.Conflict($"Email '{email}' is already registered.");
    
    public static Error TokenNotFound() 
        => Error.NotFound("Invitation token not found.");
    
    public static Error TokenExpired() 
        => Error.Validation("Invitation token has expired.");
    
    public static Error TokenAlreadyUsed() 
        => Error.Validation("Invitation has already been completed.");
    
    public static Error InvalidStateTransition(Guid id, Domain.InvitationState from, Domain.InvitationState to) 
        => Error.Validation($"Cannot transition invitation '{id}' from '{from}' to '{to}'.");
}