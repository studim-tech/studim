using Studim.Api.Common.Result;
using Studim.Api.Domain;

namespace Studim.Api.Features.Student;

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