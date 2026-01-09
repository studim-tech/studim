using Microsoft.EntityFrameworkCore;
using Studim.Api.Common.Result;
using Studim.Api.Infrastructure;

namespace Studim.Api.Features.Student.Status.GetNext;

public interface IGetNextStatesHandler
{
    /// <summary>
    /// Gets available next statuses for a student.
    /// </summary>
    Task<Result<StudentStatusNextResponse>> HandleAsync(
        long studentId, CancellationToken ct);
}

public class GetNextStatesHandler(AppDbContext dbContext) : IGetNextStatesHandler
{
    public async Task<Result<StudentStatusNextResponse>> HandleAsync(
        long studentId, CancellationToken ct)
    {
        var student = await dbContext.Students
            .AsNoTracking()
            .FirstOrDefaultAsync(s => s.Id == studentId, ct);

        if (student is null)
            return StudentErrors.NotFound();

        return new StudentStatusNextResponse(
            student.GetAllowedNextStatuses());
    }
}
