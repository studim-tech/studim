using Microsoft.EntityFrameworkCore;
using Studim.Api.Common.Result;
using Studim.Api.Infrastructure;

namespace Studim.Api.Features.Document.GetType;

public record GetDocumentTypeDetailResponse(
    long Id,
    string Name,
    string Code,
    string? Description,
    DateTime CreatedAt,
    DateTime? UpdatedAt);

public interface IGetDocumentTypeHandler
{
    /// <summary>
    /// Retrieves a document type by its ID.
    /// </summary>
    Task<Result<GetDocumentTypeDetailResponse>> HandleAsync(
        long id, CancellationToken ct);
}

public class GetDocumentTypeHandler(AppDbContext dbContext) : IGetDocumentTypeHandler
{
    public async Task<Result<GetDocumentTypeDetailResponse>> HandleAsync(long id, CancellationToken ct)
    {
        var documentType = await dbContext.DocumentTypes
            .AsNoTracking()
            .FirstOrDefaultAsync(t => t.Id == id, ct);

        if (documentType is null)
            return DocumentErrors.DocumentTypeNotFound(id);

        return documentType.ToDocumentTypeDetailResponse();
    }
}