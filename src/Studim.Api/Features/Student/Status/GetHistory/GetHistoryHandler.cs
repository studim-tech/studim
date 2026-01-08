using Microsoft.EntityFrameworkCore;
using Studim.Api.Common.Result;
using Studim.Api.Infrastructure;

namespace Studim.Api.Features.Student.Status.GetHistory;

public interface IGetHistoryHandler
{
    /// <summary>
    /// Gets the status change history for a student.
    /// </summary>
    Task<Result<StudentStatusHistoryResponse>> HandleAsync(
        long studentId, CancellationToken ct);
}

public class GetHistoryHandler(AppDbContext dbContext) : IGetHistoryHandler
{
    public async Task<Result<StudentStatusHistoryResponse>> HandleAsync(
        long studentId, CancellationToken ct)
    {
        var studentExists = await dbContext.Students
            .AsNoTracking()
            .AnyAsync(s => s.Id == studentId, ct);

        if (!studentExists)
            return StudentErrors.NotFound();

        var history = await dbContext.StudentStatusHistory
            .AsNoTracking()
            .Where(h => h.StudentId == studentId)
            .OrderByDescending(h => h.CreatedAt)
            .ToListAsync(ct);

        return new StudentStatusHistoryResponse(
            history.Select(h => h.ToHistoryItem()).ToList());
    }
}
