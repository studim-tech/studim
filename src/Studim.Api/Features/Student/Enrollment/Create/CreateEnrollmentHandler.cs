using FluentValidation;
using Microsoft.EntityFrameworkCore;
using Studim.Api.Common.Result;
using Studim.Api.Domain;
using Studim.Api.Features.Enrollment;
using Studim.Api.Features.University;
using Studim.Api.Infrastructure;

namespace Studim.Api.Features.Student.Enrollment.Create;

public interface ICreateEnrollmentHandler
{
    /// <summary>
    /// Handles the creation of a new enrollment for a student.
    /// </summary>
    /// <param name="studentId"></param>
    /// <param name="request"></param>
    /// <param name="ct"></param>
    /// <returns></returns>
    Task<Result<EnrollmentResponse>> HandleAsync(
        long studentId,
        EnrollmentCreateRequest request,
        CancellationToken ct);
}

public class CreateEnrollmentHandler(
    IValidator<EnrollmentCreateRequest> validator,
    AppDbContext dbContext) : ICreateEnrollmentHandler
{
    public async Task<Result<EnrollmentResponse>> HandleAsync(
        long studentId, EnrollmentCreateRequest request, CancellationToken ct)
    {
        var validationResult = await validator.ValidateAsync(request, ct);
        if (!validationResult.IsValid)
            return validationResult.ToError();

        var student = await dbContext.Students
            .FindAsync([studentId], ct);
        if (student is null)
            return StudentErrors.NotFound();

        var universityExists = await dbContext.Universities
            .AnyAsync(u => u.Id == request.UniversityId, ct);
        if (!universityExists)
            return UniversityErrors.NotFound(request.UniversityId);

        var existingEnrollment = await dbContext.Enrollments
            .AnyAsync(e => e.StudentId == studentId 
                          && e.UniversityId == request.UniversityId 
                          && e.Status == EnrollmentStatus.Enrolled, ct);
        if (existingEnrollment)
            return EnrollmentErrors.AlreadyEnrolled(studentId, request.UniversityId);

        var enrollment = request.ToDomain(studentId);

        dbContext.Enrollments.Add(enrollment);
        await dbContext.SaveChangesAsync(ct);

        return enrollment.ToResponse();
    }
}
