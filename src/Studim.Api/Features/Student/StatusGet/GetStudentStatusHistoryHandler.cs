using Microsoft.EntityFrameworkCore;
using Studim.Api.Common.Result;
using Studim.Api.Domain;
using Studim.Api.Infrastructure;

namespace Studim.Api.Features.Student.StatusGet;

public record StatusHistoryResponse(
    long Id,
    StudentStatus FromStatus,
    StudentStatus ToStatus,
    string? Comment,
    DateTime CreatedAt);

public interface IGetStatusHistoryHandler
{
    /// <summary>
    /// Gets the status change history for a student.
    /// </summary>
    /// <param name="studentId"></param>
    /// <param name="ct"></param>
    /// <returns></returns>
    Task<Result<IReadOnlyList<StatusHistoryResponse>>> HandleAsync(
        long studentId, 
        CancellationToken ct);
}

public class GetStudentStatusHistoryHandler(AppDbContext dbContext) : IGetStatusHistoryHandler
{
    public async Task<Result<IReadOnlyList<StatusHistoryResponse>>> HandleAsync(
        long studentId, CancellationToken ct)
    {
        var studentExists = await dbContext.Students
            .AnyAsync(s => s.Id == studentId, ct);

        if (!studentExists)
            return StudentErrors.NotFound(studentId);

        var history = await dbContext.StudentStatusHistory
            .AsNoTracking()
            .Where(h => h.StudentId == studentId)
            .OrderByDescending(h => h.CreatedAt)
            .Select(h => h.ToResponse())
            .ToListAsync(ct);

        return history;
    }
}