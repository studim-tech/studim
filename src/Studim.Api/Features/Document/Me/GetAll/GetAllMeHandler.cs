using System.Security.Claims;
using Microsoft.EntityFrameworkCore;
using Studim.Api.Common.Extensions;
using Studim.Api.Common.Interfaces;
using Studim.Api.Common.Result;
using Studim.Api.Features.Auth;
using Studim.Api.Infrastructure;

namespace Studim.Api.Features.Document.Me.GetAll;

public interface IGetAllMeDocumentsHandler
{
    /// <summary>
    /// Get all documents for the current user
    /// </summary>
    /// <param name="claims"></param>
    /// <param name="ct"></param>
    /// <returns></returns>
    Task<Result<IEnumerable<DocumentDetailsListItem>>> HandleAsync(
        ClaimsPrincipal claims, 
        CancellationToken ct);
}

public class GetAllMeHandler(
    AppDbContext dbContext,
    IFileStorage fileStorage) : IGetAllMeDocumentsHandler
{
    public async Task<Result<IEnumerable<DocumentDetailsListItem>>> HandleAsync(ClaimsPrincipal claims, CancellationToken ct)
    {
        var usedId = claims.TryGetUserId();
        if (usedId is null)
            return AuthErrors.UserNotAuthorized();
        
        var documents = await dbContext.Documents
            .AsNoTracking()
                .Include(x => x.Student)
                .Include(x => x.Type)
                .Include(x => x.Files)
            .AsSplitQuery()
            .Where(d => d.Student!.UserId == usedId)
            .ToListAsync(ct);
        
        var result = new List<DocumentDetailsListItem>();
        foreach (var document in documents)
        {
            result.Add(await document.ToDetailsListItemAsync(fileStorage, ct));
        }
        
        return result;
    }
}