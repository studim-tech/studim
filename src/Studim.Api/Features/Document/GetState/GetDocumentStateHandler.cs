using Microsoft.EntityFrameworkCore;
using Studim.Api.Common.Result;
using Studim.Api.Domain;
using Studim.Api.Infrastructure;

namespace Studim.Api.Features.Document.GetState;

public record GetAvailableStatesResponse(
    IReadOnlyList<DocumentState> AvailableStates);

public record StateHistoryResponse(
    long Id,
    DocumentState FromStatus,
    DocumentState ToStatus,
    DateTime CreatedAt);

public record GetHistoryStatesResponse(
    IReadOnlyList<StateHistoryResponse> History);

public interface IGetDocumentStateHandler
{
    /// <summary>
    /// Gets next available states for a document.
    /// </summary>
    /// <param name="documentId"></param>
    /// <param name="ct"></param>
    /// <returns></returns>
    Task<Result<GetAvailableStatesResponse>> HandleAvailableAsync(
        long documentId, CancellationToken ct);
    
    /// <summary>
    /// Gets state change history for a document.
    /// </summary>
    /// <param name="documentId"></param>
    /// <param name="ct"></param>
    /// <returns></returns>
    Task<Result<GetHistoryStatesResponse>> HandleHistoryAsync(
        long documentId, CancellationToken ct);
}

public class GetDocumentStateHandler(AppDbContext dbContext) : IGetDocumentStateHandler
{
    public async Task<Result<GetAvailableStatesResponse>> HandleAvailableAsync(long documentId, CancellationToken ct)
    {
        var document = await dbContext.StudentDocuments
            .AsNoTracking()
            .FirstOrDefaultAsync(d => d.Id == documentId, ct);

        if (document is null)
            return DocumentErrors.DocumentNotFound(documentId);

        return document.GetAllowedNextStates().ToGetAvailableStatesResponse();
    }

    public async Task<Result<GetHistoryStatesResponse>> HandleHistoryAsync(long documentId, CancellationToken ct)
    {
        var documentExists = await dbContext.StudentDocuments
            .AsNoTracking()
            .AnyAsync(d => d.Id == documentId, ct);

        if (!documentExists)
            return DocumentErrors.DocumentNotFound(documentId);

        var history = await dbContext.DocumentStateHistory
            .AsNoTracking()
            .Where(h => h.DocumentId == documentId)
            .OrderByDescending(h => h.CreatedAt)
            .ToListAsync(ct);

        return history.ToHistoryStatesResponse();
    }
}
