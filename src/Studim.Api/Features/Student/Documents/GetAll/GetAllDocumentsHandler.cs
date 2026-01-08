using System.Security.Claims;
using Microsoft.EntityFrameworkCore;
using Studim.Api.Common.Extensions;
using Studim.Api.Common.Result;
using Studim.Api.Features.Document;
using Studim.Api.Infrastructure;

namespace Studim.Api.Features.Student.Documents.GetAll;

public interface IGetAllDocumentsHandler
{
    /// <summary>
    /// Gets all documents for the current student.
    /// </summary>
    /// <param name="claims"></param>
    /// <param name="ct"></param>
    /// <returns></returns>
    Task<Result<IEnumerable<DocumentListItem>>> HandleAsync(
        ClaimsPrincipal claims, CancellationToken ct);
}

public class GetAllDocumentsHandler(AppDbContext dbContext) : IGetAllDocumentsHandler
{
    public async Task<Result<IEnumerable<DocumentListItem>>> HandleAsync(
        ClaimsPrincipal claims, CancellationToken ct)
    {
        var userId = claims.TryGetUserId();
        if (userId is null)
            return AuthErrors.UserNotFound();
        
        var studentExists = await dbContext.Students
            .AnyAsync(s => s.UserId == userId, ct);
        if (!studentExists)
            return StudentErrors.NotFound();
        
        var documents = await dbContext.Documents
            .AsNoTracking()
            .Where(d => d.Student!.UserId == userId)
            .Select(d => d.ToListItem())
            .ToListAsync(ct);
        
        return documents;
    }
}