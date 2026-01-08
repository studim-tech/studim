using Microsoft.EntityFrameworkCore;
using Studim.Api.Common.Result;
using Studim.Api.Infrastructure;

namespace Studim.Api.Features.Document.State.GetHistory;

public interface IGetHistoryStateMapper
{ 
    /// <summary>
    /// Gets state change history for a document.
    /// </summary>
    /// <param name="documentId"></param>
    /// <param name="ct"></param>
    /// <returns></returns>
    Task<Result<DocumentStateHistoryResponse>> HandleAsync(
        long documentId, CancellationToken ct);
}

public class GetHistoryStatesHandler(AppDbContext dbContext) : IGetHistoryStateMapper
{
    public async Task<Result<DocumentStateHistoryResponse>> HandleAsync(
        long documentId, CancellationToken ct)
    {
        var documentExists = await dbContext.Documents
            .AsNoTracking()
            .AnyAsync(d => d.Id == documentId, ct);
        if (!documentExists)
            return DocumentErrors.DocumentNotFound(documentId);

        var history = await dbContext.DocumentStateHistory
            .AsNoTracking()
            .Where(h => h.DocumentId == documentId)
            .OrderByDescending(h => h.CreatedAt)
            .ToListAsync(ct);

        return new DocumentStateHistoryResponse(
            history.Select(h => h.ToHistoryItem()).ToList());
    }
}