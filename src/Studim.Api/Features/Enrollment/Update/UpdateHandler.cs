using FluentValidation;
using Microsoft.EntityFrameworkCore;
using Studim.Api.Common.Result;
using Studim.Api.Domain;
using Studim.Api.Infrastructure;

namespace Studim.Api.Features.Enrollment.Update;

public record UpdateEnrollmentRequest(
    long? UniversityId);

public record UpdateEnrollmentResponse(
    long Id,
    long StudentId,
    long UniversityId,
    EnrollmentStatus Status,
    DateTime CreatedAt,
    DateTime? UpdatedAt,
    DateTime? StatusChangedAt);

public interface IUpdateHandler
{
    /// <summary>
    /// Handles the update of an enrollment.
    /// </summary>
    Task<Result<UpdateEnrollmentResponse>> HandleAsync(
        long id,
        UpdateEnrollmentRequest request,
        CancellationToken ct);
}

public class UpdateHandler(
    IValidator<UpdateEnrollmentRequest> validator,
    AppDbContext dbContext) : IUpdateHandler
{
    public async Task<Result<UpdateEnrollmentResponse>> HandleAsync(
        long id, UpdateEnrollmentRequest request, CancellationToken ct)
    {
        var validationResult = await validator.ValidateAsync(request, ct);
        if (!validationResult.IsValid)
            return validationResult.ToError();

        var enrollment = await dbContext.Enrollments
            .FirstOrDefaultAsync(e => e.Id == id, ct);
        if (enrollment is null)
            return EnrollmentErrors.NotFound();

        if (request.UniversityId.HasValue)
        {
            var university = await dbContext.Universities
                .AsNoTracking()
                .FirstOrDefaultAsync(u => u.Id == request.UniversityId, ct);
            
            if (university is null)
                return EnrollmentErrors.UniversityNotFound(request.UniversityId.Value);
        }

        enrollment.Update(
            universityId: request.UniversityId);
        
        await dbContext.SaveChangesAsync(ct);
        return enrollment.ToResponse();
    }
}
