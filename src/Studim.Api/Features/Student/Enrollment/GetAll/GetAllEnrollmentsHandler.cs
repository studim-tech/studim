using Microsoft.EntityFrameworkCore;
using Studim.Api.Common.Result;
using Studim.Api.Domain;
using Studim.Api.Infrastructure;

namespace Studim.Api.Features.Student.Enrollment.GetAll;

public record GetStudentEnrollmentResponse(
    long Id,
    long StudentId,
    long UniversityId,
    string? UniversityName,
    EnrollmentStatus Status,
    DateTime CreatedAt,
    DateTime? UpdatedAt,
    DateTime? StatusChangedAt);

public interface IGetAllEnrollmentsHandler
{
    /// <summary>
    /// Gets all enrollments for a specific student.
    /// </summary>
    Task<Result<IEnumerable<GetStudentEnrollmentResponse>>> HandleAsync(
        long studentId,
        CancellationToken ct);
}

public class GetAllEnrollmentsHandler(AppDbContext dbContext) : IGetAllEnrollmentsHandler
{
    public async Task<Result<IEnumerable<GetStudentEnrollmentResponse>>> HandleAsync(
        long studentId,
        CancellationToken ct)
    {
        var studentExists = await dbContext.Students
            .AnyAsync(s => s.Id == studentId, ct);
        if (!studentExists)
            return StudentErrors.NotFound();

        var enrollments = await dbContext.Enrollments
            .Include(e => e.University)
            .Where(e => e.StudentId == studentId)
            .Select(e => e.ToResponse())
            .ToListAsync(ct);

        return enrollments;
    }
}
