using System.Security.Claims;
using Microsoft.EntityFrameworkCore;
using Studim.Api.Common.Extensions;
using Studim.Api.Common.Result;
using Studim.Api.Features.Auth;
using Studim.Api.Infrastructure;

namespace Studim.Api.Features.User.Me.Get;

public interface IGetMeHandler
{
    /// <summary>
    /// Gets the current user's information.
    /// </summary>
    /// <param name="user">The claims principal representing the authenticated user</param>
    /// <param name="ct">Cancellation token</param>
    /// <returns>Result containing the user's information or an error</returns>
    Task<Result<UserDetailResponse>> HandleAsync(
        ClaimsPrincipal user, CancellationToken ct);
}

public class GetMeHandler(AppDbContext dbContext) : IGetMeHandler
{
    public async Task<Result<UserDetailResponse>> HandleAsync(
        ClaimsPrincipal user, CancellationToken ct)
    {
        var userId = user.TryGetUserId();
        if (userId is null)
            return AuthErrors.UserNotAuthorized();
        
        var dbUser = await dbContext.Users
                .Include(u => u.Student)
                .Include(u => u.Curator)
            .FirstOrDefaultAsync(u => u.Id == userId, ct);
        if (dbUser is null)
            return AuthErrors.UserNotAuthorized();
        
        return dbUser.ToDetailResponse();
    }
}