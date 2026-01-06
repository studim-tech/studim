using FluentValidation;
using Microsoft.EntityFrameworkCore;
using Studim.Api.Common.Result;
using Studim.Api.Domain;
using Studim.Api.Infrastructure;

namespace Studim.Api.Features.Enrollment.Status.Update;

public record UpdateEnrollmentStatusRequest(
    EnrollmentStatus Status);

public record UpdateEnrollmentStatusResponse(
    long Id,
    long StudentId,
    long UniversityId,
    EnrollmentStatus Status,
    DateTime CreatedAt,
    DateTime? UpdatedAt,
    DateTime? StatusChangedAt);

public interface IUpdateStatusHandler
{
    /// <summary>
    /// Updates the status of an existing enrollment.
    /// </summary>
    /// <param name="id"></param>
    /// <param name="request"></param>
    /// <param name="ct"></param>
    /// <returns></returns>
    Task<Result<UpdateEnrollmentStatusResponse>> HandleAsync(
        long id,
        UpdateEnrollmentStatusRequest request,
        CancellationToken ct);
}

public class UpdateStatusHandler(
    IValidator<UpdateEnrollmentStatusRequest> validator,
    AppDbContext dbContext) : IUpdateStatusHandler
{
    public async Task<Result<UpdateEnrollmentStatusResponse>> HandleAsync(
        long id, UpdateEnrollmentStatusRequest request, CancellationToken ct)
    {
        var validationResult = await validator.ValidateAsync(request, ct);
        if (!validationResult.IsValid)
            return validationResult.ToError();

        var enrollment = await dbContext.Enrollments
            .Include(e => e.StatusHistory)
            .FirstOrDefaultAsync(e => e.Id == id, ct);
        if (enrollment is null)
            return EnrollmentErrors.NotFound();

        var fromStatus = enrollment.Status;
        var toStatus = request.Status;

        if (!enrollment.ChangeStatus(toStatus))
            return EnrollmentErrors.InvalidStatusTransition(id, fromStatus, toStatus);
        
        await dbContext.SaveChangesAsync(ct);
        return enrollment.ToStatusResponse();
    }
}
