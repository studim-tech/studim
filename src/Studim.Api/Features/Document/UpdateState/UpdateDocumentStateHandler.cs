using Microsoft.EntityFrameworkCore;
using Studim.Api.Common.Result;
using Studim.Api.Domain;
using Studim.Api.Infrastructure;

namespace Studim.Api.Features.Document.UpdateState;

public record UpdateDocumentStateRequest(DocumentState State);

public record UpdateDocumentStateResponse(
    long Id,
    DocumentState State,
    DateTime? UpdatedAt);

public interface IUpdateDocumentStateHandler
{
    /// <summary>
    /// Updates the state of a document.
    /// </summary>
    Task<Result<UpdateDocumentStateResponse>> HandleAsync(
        long documentId,
        UpdateDocumentStateRequest request,
        CancellationToken ct);
}

public class UpdateDocumentStateHandler(AppDbContext dbContext) : IUpdateDocumentStateHandler
{
    public async Task<Result<UpdateDocumentStateResponse>> HandleAsync(
        long documentId,
        UpdateDocumentStateRequest request,
        CancellationToken ct)
    {
        var document = await dbContext.StudentDocuments
            .Include(d => d.StateHistory)
            .FirstOrDefaultAsync(d => d.Id == documentId, ct);

        if (document is null)
            return DocumentErrors.DocumentNotFound(documentId);

        var previousState = document.State;
        
        if (!document.ChangeState(request.State))
            return DocumentErrors.InvalidStateTransition(documentId, previousState, request.State);

        await dbContext.SaveChangesAsync(ct);

        return document.ToUpdateDocumentStateResponse();
    }
}
