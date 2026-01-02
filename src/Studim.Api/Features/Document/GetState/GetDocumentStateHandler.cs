using Microsoft.EntityFrameworkCore;
using Studim.Api.Common.Result;
using Studim.Api.Domain;
using Studim.Api.Infrastructure;

namespace Studim.Api.Features.Document.GetState;

public record GetAvailableStatesResponse(
    IReadOnlyList<DocumentState> AvailableStates);

public interface IGetDocumentStateHandler
{
    /// <summary>
    /// Gets available states for a document.
    /// </summary>
    Task<Result<GetAvailableStatesResponse>> HandleAsync(long documentId, CancellationToken ct);
}

public class GetDocumentStateHandler(AppDbContext dbContext) : IGetDocumentStateHandler
{
    public async Task<Result<GetAvailableStatesResponse>> HandleAsync(long documentId, CancellationToken ct)
    {
        var document = await dbContext.StudentDocuments
            .AsNoTracking()
            .FirstOrDefaultAsync(d => d.Id == documentId, ct);

        if (document is null)
            return DocumentErrors.DocumentNotFound(documentId);

        return document.GetAllowedNextStates().ToGetAvailableStatesResponse();
    }
}
