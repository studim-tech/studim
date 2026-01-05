using System.Security.Claims;
using Microsoft.EntityFrameworkCore;
using Studim.Api.Common.Extensions;
using Studim.Api.Common.Result;
using Studim.Api.Infrastructure;

namespace Studim.Api.Features.Curator.Me.Get;

public record GetMeCuratorResponse(
    long Id,
    string FirstName,
    string LastName,
    DateTime CreatedAt,
    DateTime? UpdatedAt);

public interface IGetMeHandler
{
    /// <summary>
    /// Gets me
    /// </summary>
    /// <param name="claims"></param>
    /// <param name="ct"></param>
    /// <returns></returns>
    Task<Result<GetMeCuratorResponse>> HandleAsync(ClaimsPrincipal claims, CancellationToken ct);
}

public class GetMeHandler(AppDbContext dbContext) : IGetMeHandler
{
    public async Task<Result<GetMeCuratorResponse>> HandleAsync(ClaimsPrincipal claims, CancellationToken ct)
    {
        var curatorId = claims.TryGetUserId();
        if (curatorId is null)
            return AuthErrors.UserNotFound();

        var curator = await dbContext.Curators
            .AsNoTracking()
            .FirstOrDefaultAsync(c => c.Id == curatorId, ct);
        
        if (curator is null)
            return CuratorErrors.NotFound(curatorId.Value);

        return curator.ToResponse();        
    }
}