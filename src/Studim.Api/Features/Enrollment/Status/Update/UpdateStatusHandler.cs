using FluentValidation;
using Microsoft.EntityFrameworkCore;
using Studim.Api.Common.Result;
using Studim.Api.Infrastructure;

namespace Studim.Api.Features.Enrollment.Status.Update;

public interface IUpdateStatusHandler
{
    /// <summary>
    /// Updates the status of an existing enrollment.
    /// </summary>
    /// <param name="id"></param>
    /// <param name="request"></param>
    /// <param name="ct"></param>
    /// <returns></returns>
    Task<Result<EnrollmentResponse>> HandleAsync(
        long id,
        EnrollmentStatusUpdateRequest request,
        CancellationToken ct);
}

public class UpdateStatusHandler(
    IValidator<EnrollmentStatusUpdateRequest> validator,
    AppDbContext dbContext) : IUpdateStatusHandler
{
    public async Task<Result<EnrollmentResponse>> HandleAsync(
        long id, EnrollmentStatusUpdateRequest request, CancellationToken ct)
    {
        var validationResult = await validator.ValidateAsync(request, ct);
        if (!validationResult.IsValid)
            return validationResult.ToError();

        var enrollment = await dbContext.Enrollments
                .Include(e => e.StatusHistory)
            .AsSplitQuery()
            .FirstOrDefaultAsync(e => e.Id == id, ct);
        if (enrollment is null)
            return EnrollmentErrors.NotFound(id);

        var fromStatus = enrollment.Status;
        var toStatus = request.Status;

        if (!enrollment.ChangeStatus(toStatus))
            return EnrollmentErrors.InvalidStatusTransition(id, fromStatus, toStatus);
        
        await dbContext.SaveChangesAsync(ct);
        return enrollment.ToResponse();
    }
}
