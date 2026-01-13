using System.Security.Claims;
using Microsoft.EntityFrameworkCore;
using Studim.Api.Common.Extensions;
using Studim.Api.Common.Result;
using Studim.Api.Features.Auth;
using Studim.Api.Infrastructure;

namespace Studim.Api.Features.Curator.Me.Get;

public interface IGetMeHandler
{
    /// <summary>
    /// Gets me
    /// </summary>
    /// <param name="claims"></param>
    /// <param name="ct"></param>
    /// <returns></returns>
    Task<Result<CuratorDetailResponse>> HandleAsync(ClaimsPrincipal claims, CancellationToken ct);
}

public class GetMeHandler(AppDbContext dbContext) : IGetMeHandler
{
    public async Task<Result<CuratorDetailResponse>> HandleAsync(ClaimsPrincipal claims, CancellationToken ct)
    {
        var curatorId = claims.TryGetUserId();
        if (curatorId is null)
            return AuthErrors.UserNotAuthorized();

        var curator = await dbContext.Curators
                .Include(x => x.User)
            .AsNoTracking()
            .FirstOrDefaultAsync(c => c.Id == curatorId, ct);
        
        if (curator is null)
            return CuratorErrors.NotFound(curatorId);

        return curator.ToDetailResponse();        
    }
}