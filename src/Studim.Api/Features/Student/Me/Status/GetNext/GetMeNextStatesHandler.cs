using System.Security.Claims;
using Microsoft.EntityFrameworkCore;
using Studim.Api.Common.Extensions;
using Studim.Api.Common.Result;
using Studim.Api.Features.Auth;
using Studim.Api.Features.Student.Status.GetNext;
using Studim.Api.Infrastructure;

namespace Studim.Api.Features.Student.Me.Status.GetNext;

public interface IGetMeNextStatesHandler
{
    /// <summary>
    /// Gets available next statuses for the current user's student profile.
    /// </summary>
    Task<Result<GetNextStudentStatusesResponse>> HandleAsync(
        ClaimsPrincipal claims,
        CancellationToken ct);
}

public class GetMeNextStatesHandler(AppDbContext dbContext) : IGetMeNextStatesHandler
{
    public async Task<Result<GetNextStudentStatusesResponse>> HandleAsync(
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

        return new GetNextStudentStatusesResponse(
            student.GetAllowedNextStatuses());
    }
}
