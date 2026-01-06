using System.Security.Claims;
using Microsoft.EntityFrameworkCore;
using Studim.Api.Common.Extensions;
using Studim.Api.Common.Result;
using Studim.Api.Features.Auth;
using Studim.Api.Features.Student.Status.GetHistory;
using Studim.Api.Infrastructure;

namespace Studim.Api.Features.Student.Me.Status.GetHistory;

public interface IGetMeHistoryHandler
{
    /// <summary>
    /// Gets the status change history for the current user's student profile.
    /// </summary>
    Task<Result<GetHistoryStudentStatusesResponse>> HandleAsync(
        ClaimsPrincipal claims,
        CancellationToken ct);
}

public class GetMeHistoryHandler(AppDbContext dbContext) : IGetMeHistoryHandler
{
    public async Task<Result<GetHistoryStudentStatusesResponse>> HandleAsync(
        ClaimsPrincipal claims,
        CancellationToken ct)
    {
        var userId = claims.TryGetUserId();
        if (userId is null)
            return AuthErrors.UserNotFound();

        var student = await dbContext.Students
            .AsNoTracking()
            .FirstOrDefaultAsync(s => s.UserId == userId, ct);

        if (student is null)
            return StudentErrors.NotFound();

        var history = await dbContext.StudentStatusHistory
            .AsNoTracking()
            .Where(h => h.StudentId == student.Id)
            .OrderByDescending(h => h.CreatedAt)
            .ToListAsync(ct);

        return new GetHistoryStudentStatusesResponse(
            history.Select(h => h.ToResponse()).ToList());
    }
}
