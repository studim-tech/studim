using Microsoft.EntityFrameworkCore;
using Studim.Api.Common.Result;
using Studim.Api.Domain;
using Studim.Api.Infrastructure;

namespace Studim.Api.Features.Student.GetStatus;

public record StatusHistoryResponse(
    long Id,
    StudentStatus FromStatus,
    StudentStatus ToStatus,
    string? Comment,
    DateTime CreatedAt);

public record HistoryStatusesResponse(
    IReadOnlyList<StatusHistoryResponse> StatusHistories);

public record AvailableStatusesResponse(
    IReadOnlyList<StudentStatus> AvailableStatuses);

public interface IGetStatusHandler
{
    /// <summary>
    /// Gets the status change history for a student.
    /// </summary>
    /// <param name="studentId"></param>
    /// <param name="ct"></param>
    /// <returns></returns>
    Task<Result<HistoryStatusesResponse>> HandleHistoryStatusesAsync(
        long studentId, CancellationToken ct);
    
    /// <summary>
    /// Gets next available statuses for a student.
    /// </summary>
    /// <param name="studentId"></param>
    /// <param name="ct"></param>
    /// <returns></returns>
    Task<Result<AvailableStatusesResponse>> HandleAvailableStatusesAsync(
        long studentId, CancellationToken ct);
}

public class GetStudentStatusHandler(AppDbContext dbContext) : IGetStatusHandler
{
    public async Task<Result<HistoryStatusesResponse>> HandleHistoryStatusesAsync(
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

        return new HistoryStatusesResponse(history);
    }

    public async Task<Result<AvailableStatusesResponse>> HandleAvailableStatusesAsync(
        long studentId, CancellationToken ct)
    {
        var student = await dbContext.Students
            .AsNoTracking()
            .FirstOrDefaultAsync(s => s.Id == studentId, ct);
        
        if (student is null)
            return StudentErrors.NotFound(studentId);

        return new AvailableStatusesResponse(student.GetAllowedNextStatuses());
    }
}