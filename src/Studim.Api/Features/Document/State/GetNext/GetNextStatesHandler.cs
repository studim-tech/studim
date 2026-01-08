using Microsoft.EntityFrameworkCore;
using Studim.Api.Common.Result;
using Studim.Api.Infrastructure;

namespace Studim.Api.Features.Document.State.GetNext;

public interface IGetNextStateHandler
{
    /// <summary>
    /// Gets available next states for a document.
    /// </summary>
    /// <param name="documentId"></param>
    /// <param name="ct"></param>
    /// <returns></returns>
    Task<Result<DocumentStateNextResponse>> HandleAsync(
        long documentId, CancellationToken ct);
}

public class GetNextStatesHandler(AppDbContext dbContext)  : IGetNextStateHandler
{
    public async Task<Result<DocumentStateNextResponse>> HandleAsync(long documentId, CancellationToken ct)
    {
        var document = await dbContext.Documents
            .AsNoTracking()
            .FirstOrDefaultAsync(d => d.Id == documentId, ct);

        if (document is null)
            return DocumentErrors.DocumentNotFound(documentId);

        return new DocumentStateNextResponse(
            document.GetAllowedNextStates());
    }
}