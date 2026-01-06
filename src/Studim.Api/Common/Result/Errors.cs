using System.Runtime.InteropServices.JavaScript;
using Studim.Api.Domain;

namespace Studim.Api.Common.Result;

/// <summary>
/// Represents an error with a code, description, and optional validation errors.
/// </summary>
public sealed record Error(
    string Code, 
    string Description,
    IReadOnlyList<ValidationError>? ValidationErrors = null)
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
    public static Error NotFound(long id) 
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
    
    public static Error InvalidStateTransition(long id, Domain.InvitationState from, Domain.InvitationState to) 
        => Error.Validation($"Cannot transition invitation '{id}' from '{from}' to '{to}'.");
}

/// <summary>
/// Domain-specific errors for Student feature
/// </summary>
public static class StudentErrors
{
    public static Error NotFound() 
        => Error.NotFound($"Student with was not found.");
    
    public static Error EmailAlreadyExists(string email) 
        => Error.Conflict($"Student with email '{email}' already exists.");
    
    public static Error ValidationFailed(string message)
        => Error.Validation(message);
    
    public static Error InvalidStatusTransition(long studentId, StudentStatus fromStatus, StudentStatus toStatus) 
        => Error.Validation($"Invalid status transition for student ID '{studentId}': from '{fromStatus}' to '{toStatus}'.");
    
    public static Error DocumentRequirementNotFound(long requirementId) 
        => Error.NotFound($"Document requirement with ID '{requirementId}' was not found.");
}

/// <summary>
/// Domain-specific errors for Document feature
/// </summary>
public static class DocumentErrors
{
    public static Error StudentNotFound() 
        => Error.NotFound($"Student was not found.");
    public static Error EmptyFile() 
        => Error.Validation("Uploaded file is empty.");
    public static Error DocumentNotFound(long documentId) 
        => Error.NotFound($"Document with ID '{documentId}' was not found.");
    public static Error BlobNotFound(long blobId) 
        => Error.NotFound($"Document blob with ID '{blobId}' was not found.");
    public static Error RequirementNotFound(long requirementId) 
        => Error.NotFound($"Document requirement with ID '{requirementId}' was not found.");
    public static Error DocumentTypeNotFound(long typeId) 
        => Error.NotFound($"Document type with ID '{typeId}' was not found.");
    public static Error DocumentTypeCodeExists(string code) 
        => Error.Conflict($"Document type with code '{code}' already exists.");
    public static Error InvalidStateTransition(long documentId, DocumentState fromState, DocumentState toState) 
        => Error.Validation($"Invalid state transition for document ID '{documentId}': from '{fromState}' to '{toState}'.");
    public static Error DocumentAlreadyExists(long studentId, long requirementId) 
        => Error.Conflict($"Student '{studentId}' already has a document for requirement '{requirementId}'.");
    public static Error NoFilesProvided() 
        => Error.Validation("At least one file must be provided.");
    public static Error FileTooLarge(string fileName, long maxSizeBytes)
        => Error.Validation($"File '{fileName}' exceeds maximum size of {maxSizeBytes / 1024 / 1024}MB.");
    public static Error InvalidFileType(string fileName, string contentType)
        => Error.Validation($"File '{fileName}' has invalid content type '{contentType}'.");
}

/// <summary>
/// Domain-specific errors for Auth feature
/// </summary>
public static class AuthErrors
{
    public static Error UserNotFound() =>
       Error.NotFound("User not found");
    
    public static Error MissingClaims() 
        => new("Auth.MissingClaims", "Missing required claims from provider");

    public static Error NoInvitation(string email) 
        => new("Auth.NoInvitation", $"No valid invitation found for email '{email}'");
}

public static class CuratorErrors
{
    public static Error NotFound() 
        => Error.NotFound($"Curator was not found.");
    
    public static Error AlreadyExists(long id) 
        => Error.Conflict($"Curator profile for user ID '{id}' already exists.");
}

public static class AddressErrors
{
    public static Error NotFound() 
        => Error.NotFound($"Address was not found.");
}

public static class EnrollmentErrors
{
    public static Error NotFound() 
        => Error.NotFound("Enrollment was not found.");
    
    public static Error UniversityNotFound(long universityId) 
        => Error.NotFound($"University with ID '{universityId}' was not found.");
    
    public static Error AlreadyEnrolled(long studentId, long universityId) 
        => Error.Conflict($"Student '{studentId}' is already enrolled at university '{universityId}'.");
    
    public static Error InvalidStatusTransition(long enrollmentId, EnrollmentStatus fromStatus, EnrollmentStatus toStatus) 
        => Error.Validation($"Invalid status transition for enrollment ID '{enrollmentId}': from '{fromStatus}' to '{toStatus}'.");
}

public static class UniversityErrors
{
    public static Error NotFound() 
        => Error.NotFound("University was not found.");
    
    public static Error NameAlreadyExists(string name) 
        => Error.Conflict($"University with name '{name}' already exists.");
}

public static class SpecializationErrors
{
    public static Error NotFound() 
        => Error.NotFound("Specialization was not found.");
    
    public static Error NameAlreadyExists(string name) 
        => Error.Conflict($"Specialization with name '{name}' already exists in this university.");
}

