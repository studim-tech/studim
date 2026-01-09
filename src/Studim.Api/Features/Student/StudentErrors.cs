using Studim.Api.Common.Result;
using Studim.Api.Domain;

namespace Studim.Api.Features.Student;

public static class StudentErrors
{
    public static Error NotFound() 
        => Error.NotFound($"Student with was not found.");
    
    public static Error InvalidStatusTransition(long studentId, StudentStatus fromStatus, StudentStatus toStatus) 
        => Error.Validation($"Invalid status transition for student ID '{studentId}': from '{fromStatus}' to '{toStatus}'.");
}