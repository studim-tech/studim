using Microsoft.EntityFrameworkCore;
using Studim.Api.Common.Result;
using Studim.Api.Features.Enrollment;
using Studim.Api.Infrastructure;

namespace Studim.Api.Features.Student.Enrollment.GetAll;

public interface IGetAllEnrollmentsHandler
{
    /// <summary>
    /// Gets all enrollments for a specific student.
    /// </summary>
    Task<Result<IEnumerable<EnrollmentListItem>>> HandleAsync(
        long studentId,
        CancellationToken ct);
}

public class GetAllEnrollmentsHandler(AppDbContext dbContext) : IGetAllEnrollmentsHandler
{
    public async Task<Result<IEnumerable<EnrollmentListItem>>> HandleAsync(
        long studentId,
        CancellationToken ct)
    {
        var studentExists = await dbContext.Students
            .AnyAsync(s => s.Id == studentId, ct);
        if (!studentExists)
            return StudentErrors.NotFound();

        var enrollments = await dbContext.Enrollments
                .Include(e => e.Specialization)
            .Where(e => e.StudentId == studentId)
            .Select(e => e.ToListItem())
            .ToListAsync(ct);

        return enrollments;
    }
}
