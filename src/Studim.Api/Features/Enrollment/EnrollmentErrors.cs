using Studim.Api.Common.Result;
using Studim.Api.Domain;

namespace Studim.Api.Features.Enrollment;

public static class EnrollmentErrors
{
    public static Error NotFound(long id) 
        => Error.NotFound($"Enrollment with ID '{id}' was not found.");
    
    public static Error AlreadyEnrolled(long studentId, long specializationId) 
        => Error.Conflict($"Student with ID: '{studentId}' is already enrolled at specialization '{specializationId}'.");
    
    public static Error InvalidStatusTransition(long enrollmentId, EnrollmentStatus fromStatus, EnrollmentStatus toStatus) 
        => Error.Validation($"Invalid status transition for enrollment ID '{enrollmentId}': from '{fromStatus}' to '{toStatus}'.");
}