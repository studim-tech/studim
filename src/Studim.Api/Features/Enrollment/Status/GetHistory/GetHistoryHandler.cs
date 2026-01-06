using Microsoft.EntityFrameworkCore;
using Studim.Api.Common.Result;
using Studim.Api.Domain;
using Studim.Api.Infrastructure;

namespace Studim.Api.Features.Enrollment.Status.GetHistory;

public record EnrollmentStatusHistoryResponse(
    long Id,
    EnrollmentStatus FromStatus,
    EnrollmentStatus ToStatus,
    DateTime CreatedAt);

public record GetHistoryEnrollmentStatusesResponse(
    IReadOnlyList<EnrollmentStatusHistoryResponse> History);

public interface IGetHistoryHandler
{
    /// <summary>
    /// Gets the status change history for an enrollment.
    /// </summary>
    Task<Result<GetHistoryEnrollmentStatusesResponse>> HandleAsync(
        long enrollmentId, CancellationToken ct);
}

public class GetHistoryHandler(AppDbContext dbContext) : IGetHistoryHandler
{
    public async Task<Result<GetHistoryEnrollmentStatusesResponse>> HandleAsync(
        long enrollmentId, CancellationToken ct)
    {
        var enrollmentExists = await dbContext.Enrollments
            .AsNoTracking()
            .AnyAsync(e => e.Id == enrollmentId, ct);

        if (!enrollmentExists)
            return EnrollmentErrors.NotFound();

        var history = await dbContext.EnrollmentStatusHistory
            .AsNoTracking()
            .Where(h => h.EnrollmentId == enrollmentId)
            .OrderByDescending(h => h.CreatedAt)
            .ToListAsync(ct);

        return new GetHistoryEnrollmentStatusesResponse(
            history.Select(h => h.ToResponse()).ToList());
    }
}
