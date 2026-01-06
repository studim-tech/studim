using Microsoft.EntityFrameworkCore;
using Studim.Api.Common.Result;
using Studim.Api.Domain;
using Studim.Api.Infrastructure;

namespace Studim.Api.Features.Enrollment.Status.GetNext;

public record GetNextEnrollmentStatusesResponse(
    IReadOnlyList<EnrollmentStatus> Statuses);

public interface IGetNextStatesHandler
{
    /// <summary>
    /// Gets available next statuses for an enrollment.
    /// </summary>
    Task<Result<GetNextEnrollmentStatusesResponse>> HandleAsync(
        long enrollmentId, CancellationToken ct);
}

public class GetNextStatesHandler(AppDbContext dbContext) : IGetNextStatesHandler
{
    public async Task<Result<GetNextEnrollmentStatusesResponse>> HandleAsync(
        long enrollmentId, CancellationToken ct)
    {
        var enrollment = await dbContext.Enrollments
            .AsNoTracking()
            .FirstOrDefaultAsync(e => e.Id == enrollmentId, ct);

        if (enrollment is null)
            return EnrollmentErrors.NotFound();

        return new GetNextEnrollmentStatusesResponse(
            enrollment.GetAllowedNextStatuses());
    }
}
