using System.Security.Claims;
using Microsoft.EntityFrameworkCore;
using Studim.Api.Common.Extensions;
using Studim.Api.Common.Result;
using Studim.Api.Domain;
using Studim.Api.Features.Auth;
using Studim.Api.Infrastructure;

namespace Studim.Api.Features.Student.Me.Get;

public record GetResponse(
    long Id,
    string FirstName,
    string LastName,
    StudentStatus Status,
    DateTime? StatusChangedAt,
    DateTime CreatedAt,
    DateTime? UpdatedAt);

public interface IGetMeHandler
{
    /// <summary>
    /// Gets the current user's student profile.
    /// </summary>
    Task<Result<GetResponse>> HandleAsync(
        ClaimsPrincipal claims,
        CancellationToken ct);
}

public class GetMeMeHandler(AppDbContext dbContext) : IGetMeHandler
{
    public async Task<Result<GetResponse>> HandleAsync(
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

        return student.ToResponse();
    }
}
