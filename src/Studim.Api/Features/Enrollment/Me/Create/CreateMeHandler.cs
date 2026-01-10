using System.Security.Claims;
using FluentValidation;
using Microsoft.EntityFrameworkCore;
using Studim.Api.Common.Extensions;
using Studim.Api.Common.Result;
using Studim.Api.Domain;
using Studim.Api.Features.Student;
using Studim.Api.Features.University;
using Studim.Api.Infrastructure;

namespace Studim.Api.Features.Enrollment.Me.Create;

public interface ICreateMeHandler
{
    /// <summary>
    /// Creates a new enrollment for the currently authenticated student.
    /// </summary>
    Task<Result<EnrollmentResponse>> HandleAsync(ClaimsPrincipal claims, 
        EnrollmentCreateRequest request, CancellationToken ct);
}

public class CreateMeHandler(
    IValidator<EnrollmentCreateRequest> validator,
    AppDbContext dbContext) : ICreateMeHandler
{
    public async Task<Result<EnrollmentResponse>> HandleAsync(ClaimsPrincipal claims, EnrollmentCreateRequest request, CancellationToken ct)
    {
        var userId = claims.TryGetUserId();
        if (userId is null)
            return Auth.AuthErrors.UserNotAuthorized();
        
        var validationResult = await validator.ValidateAsync(request, ct);
        if (!validationResult.IsValid)
            return validationResult.ToError();

        var student = await dbContext.Students
            .AsNoTracking()
            .FirstOrDefaultAsync(s => s.UserId == userId, ct);
        if (student is null)
            return StudentErrors.NotFound();

        var specializationExists = await dbContext.Specializations
            .AnyAsync(u => u.Id == request.SpecializationId, ct);
        if (!specializationExists)
            return SpecializationErrors.NotFound(request.SpecializationId);

        var existingEnrollment = await dbContext.Enrollments
            .AnyAsync(e => e.StudentId == student.Id 
                           && e.SpecializationId == request.SpecializationId 
                           && e.Status == EnrollmentStatus.Enrolled, ct);
        if (existingEnrollment)
            return EnrollmentErrors.AlreadyEnrolled(student.Id, request.SpecializationId);

        var enrollment = request.ToDomain(student.Id);

        dbContext.Enrollments.Add(enrollment);
        await dbContext.SaveChangesAsync(ct);

        return enrollment.ToResponse();
    }
}