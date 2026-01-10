using System.Security.Claims;
using Microsoft.EntityFrameworkCore;
using Studim.Api.Common.Extensions;
using Studim.Api.Common.Result;
using Studim.Api.Features.Auth;
using Studim.Api.Features.Student;
using Studim.Api.Infrastructure;

namespace Studim.Api.Features.Enrollment.Me.Get;

public interface IGetMeHandler
{
    /// <summary>
    /// Gets all enrollments for the currently authenticated student.
    /// </summary>
    Task<Result<IEnumerable<EnrollmentDetailResponse>>> HandleAsync(
        ClaimsPrincipal claims,
        CancellationToken ct);
}

public class GetMeHandler(AppDbContext dbContext) : IGetMeHandler
{
    public async Task<Result<IEnumerable<EnrollmentDetailResponse>>> HandleAsync(
        ClaimsPrincipal claims,
        CancellationToken ct)
    {
        var userId = claims.TryGetUserId();
        if (userId is null)
            return AuthErrors.UserNotAuthorized();

        var student = await dbContext.Students
            .FirstOrDefaultAsync(s => s.UserId == userId, ct);
        if (student is null)
            return StudentErrors.NotFound();

        var enrollments = await dbContext.Enrollments
                .Include(e => e.Specialization)
                    .ThenInclude(s => s!.University)
            .Where(e => e.StudentId == student.Id)
            .Select(e => e.ToDetailResponse())
            .ToListAsync(ct);

        return enrollments;
    }
}
