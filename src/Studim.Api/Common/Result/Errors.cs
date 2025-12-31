using Studim.Api.Domain;

namespace Studim.Api.Common.Result;

/// <summary>
/// Represents an error with a code and description.
/// </summary>
public sealed record Error(string Code, string Description)
{
    public static readonly Error None = new(string.Empty, string.Empty);
    
    public static Error Validation(string description) => new("Validation", description);
    public static Error NotFound(string description) => new("NotFound", description);
    public static Error Conflict(string description) => new("Conflict", description);
    public static Error Forbidden(string description) => new("Forbidden", description);
    public static Error Internal(string description) => new("Internal", description);
}

/// <summary>
/// Domain-specific errors for Invitation feature
/// </summary>
public static class InvitationErrors
{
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
}

/// <summary>
/// Domain-specific errors for Student feature
/// </summary>
public static class StudentErrors
{
    public static Error NotFound(long id) 
        => Error.NotFound($"Student with ID '{id}' was not found.");
    
    public static Error EmailAlreadyExists(string email) 
        => Error.Conflict($"Student with email '{email}' already exists.");
    
    public static Error ValidationFailed(string message)
        => Error.Validation(message);
    
    public static Error InvalidStatusTransition(long studentId, StudentStatus fromStatus, StudentStatus toStatus) 
        => Error.Validation($"Invalid status transition for student ID '{studentId}': from '{fromStatus}' to '{toStatus}'.");
}
