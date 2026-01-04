using System.Security.Claims;
using Microsoft.EntityFrameworkCore;
using Studim.Api.Common.Extensions;
using Studim.Api.Common.Result;
using Studim.Api.Domain;
using Studim.Api.Infrastructure;

namespace Studim.Api.Features.User.GetMe;

public record GetMeResponse(
    long Id,
    string Email,
    string Role,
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
    Task<Result<GetMeResponse>> HandleAsync(
        ClaimsPrincipal user, CancellationToken ct);
}

public class GetMeHandler(AppDbContext dbContext) : IGetMeHandler
{
    public async Task<Result<GetMeResponse>> HandleAsync(ClaimsPrincipal user, CancellationToken ct)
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
        
        var studentInfo = dbUser.Student is not null
            ? new StudentInfo(
                dbUser.Student.Id,
                dbUser.Student.FirstName,
                dbUser.Student.LastName,
                dbUser.Student.Status)
            : null;
        
        var curatorInfo = dbUser.Curator is not null
            ? new CuratorInfo(
                dbUser.Curator.Id,
                dbUser.Curator.FirstName,
                dbUser.Curator.LastName)
            : null;
        
        return new GetMeResponse(
            dbUser.Id,
            dbUser.Email,
            dbUser.Role.ToString(),
            studentInfo,
            curatorInfo,
            dbUser.LastLoginAt,
            dbUser.CreatedAt);
    }
}