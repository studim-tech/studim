using System.Security.Claims;
using Microsoft.EntityFrameworkCore;
using Studim.Api.Common.Extensions;
using Studim.Api.Common.Result;
using Studim.Api.Features.Auth;
using Studim.Api.Infrastructure;

namespace Studim.Api.Features.Student.Me.Get;

public interface IGetMeHandler
{
    /// <summary>
    /// Gets the current user's student profile.
    /// </summary>
    Task<Result<StudentDetailResponse>> HandleAsync(
        ClaimsPrincipal claims,
        CancellationToken ct);
}

public class GetMeMeHandler(AppDbContext dbContext) : IGetMeHandler
{
    public async Task<Result<StudentDetailResponse>> HandleAsync(
        ClaimsPrincipal claims,
        CancellationToken ct)
    {
        var userId = claims.TryGetUserId();
        if (userId is null)
            return AuthErrors.UserNotAuthorized();

        var student = await dbContext.Students
            .AsNoTracking()
                .Include(x => x.User)
                .Include(x => x.Curator)
                .Include(x => x.Contacts)
            .AsSplitQuery()
            .FirstOrDefaultAsync(s => s.UserId == userId, ct);
        
        if (student is null)
            return StudentErrors.NotFound();

        return student.ToDetailResponse();
    }
}
