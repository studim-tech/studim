using Studim.Api.Common.Result;
using Studim.Api.Domain;

namespace Studim.Api.Features.Enrollment;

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