using System.Security.Claims;
using Microsoft.EntityFrameworkCore;
using Studim.Api.Common.Extensions;
using Studim.Api.Common.Result;
using Studim.Api.Domain;
using Studim.Api.Infrastructure;

namespace Studim.Api.Features.Enrollment.Me.Get;

public record GetMeEnrollmentResponse(
    long Id,
    long StudentId,
    long UniversityId,
    string? UniversityName,
    EnrollmentStatus Status,
    DateTime CreatedAt,
    DateTime? UpdatedAt,
    DateTime? StatusChangedAt);

public interface IGetMeHandler
{
    /// <summary>
    /// Gets all enrollments for the currently authenticated student.
    /// </summary>
    Task<Result<IEnumerable<GetMeEnrollmentResponse>>> HandleAsync(
        ClaimsPrincipal claims,
        CancellationToken ct);
}

public class GetMeHandler(AppDbContext dbContext) : IGetMeHandler
{
    public async Task<Result<IEnumerable<GetMeEnrollmentResponse>>> HandleAsync(
        ClaimsPrincipal claims,
        CancellationToken ct)
    {
        var userId = claims.TryGetUserId();
        if (userId is null)
            return AuthErrors.UserNotFound();

        var student = await dbContext.Students
            .FirstOrDefaultAsync(s => s.UserId == userId, ct);
        if (student is null)
            return StudentErrors.NotFound();

        var enrollments = await dbContext.Enrollments
            .Include(e => e.University)
            .Where(e => e.StudentId == student.Id)
            .Select(e => e.ToResponse())
            .ToListAsync(ct);

        return enrollments;
    }
}
