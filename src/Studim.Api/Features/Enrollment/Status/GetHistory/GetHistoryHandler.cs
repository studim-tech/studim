using Microsoft.EntityFrameworkCore;
using Studim.Api.Common.Result;
using Studim.Api.Infrastructure;

namespace Studim.Api.Features.Enrollment.Status.GetHistory;

public interface IGetHistoryHandler
{
    /// <summary>
    /// Gets the status change history for an enrollment.
    /// </summary>
    Task<Result<EnrollmentStatusHistoryResponse>> HandleAsync(
        long enrollmentId, CancellationToken ct);
}

public class GetHistoryHandler(AppDbContext dbContext) : IGetHistoryHandler
{
    public async Task<Result<EnrollmentStatusHistoryResponse>> HandleAsync(
        long enrollmentId, CancellationToken ct)
    {
        var enrollmentExists = await dbContext.Enrollments
            .AsNoTracking()
            .AnyAsync(e => e.Id == enrollmentId, ct);

        if (!enrollmentExists)
            return EnrollmentErrors.NotFound(enrollmentId);

        var history = await dbContext.EnrollmentStatusHistory
            .AsNoTracking()
            .Where(h => h.EnrollmentId == enrollmentId)
            .OrderByDescending(h => h.CreatedAt)
            .ToListAsync(ct);

        return new EnrollmentStatusHistoryResponse(
            history.Select(h => h.ToHistoryItem()).ToList());
    }
}
