using System.Security.Claims;
using Microsoft.EntityFrameworkCore;
using Studim.Api.Common.Extensions;
using Studim.Api.Common.Result;
using Studim.Api.Domain;
using Studim.Api.Infrastructure;

namespace Studim.Api.Features.User.Me.Get;

public record GetMeUserResponse(
    long Id,
    string Email,
    UserRole Role,
    StudentInfo? Student,
    CuratorInfo? Curator,
    DateTime? LastLoginAt,
    DateTime CreatedAt);

public record StudentInfo(
    long Id,
    string FirstName,
    string LastName,
    StudentStatus Status);

public record CuratorInfo(
    long Id,
    string FirstName,
    string LastName);

public interface IGetMeHandler
{
    /// <summary>
    /// Gets the current user's information.
    /// </summary>
    /// <param name="user">The claims principal representing the authenticated user</param>
    /// <param name="ct">Cancellation token</param>
    /// <returns>Result containing the user's information or an error</returns>
    Task<Result<GetMeUserResponse>> HandleAsync(
        ClaimsPrincipal user, CancellationToken ct);
}

public class GetMeMeHandler(AppDbContext dbContext) : IGetMeHandler
{
    public async Task<Result<GetMeUserResponse>> HandleAsync(
        ClaimsPrincipal user, CancellationToken ct)
    {
        var userId = user.TryGetUserId();
        if (userId is null)
            return AuthErrors.UserNotFound();
        
        var dbUser = await dbContext.Users
                .Include(u => u.Student)
                .Include(u => u.Curator)
            .FirstOrDefaultAsync(u => u.Id == userId, ct);
        if (dbUser is null)
            return AuthErrors.UserNotFound();
        
        return dbUser.ToResponse();
    }
}