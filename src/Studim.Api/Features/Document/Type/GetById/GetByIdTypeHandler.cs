using Microsoft.EntityFrameworkCore;
using Studim.Api.Common.Result;
using Studim.Api.Infrastructure;

namespace Studim.Api.Features.Document.Type.GetById;

public record GetByIdTypeResponse(
    long Id,
    string Name,
    string Code,
    string? Description,
    DateTime CreatedAt,
    DateTime? UpdatedAt);

public interface IGetByIdTypeHandler
{
    /// <summary>
    /// Retrieves a document type by its ID.
    /// </summary>
    Task<Result<GetByIdTypeResponse>> HandleAsync(
        long id, CancellationToken ct);
}

public class GetByIdTypeHandler(AppDbContext dbContext) : IGetByIdTypeHandler
{
    public async Task<Result<GetByIdTypeResponse>> HandleAsync(long id, CancellationToken ct)
    {
        var documentType = await dbContext.DocumentTypes
            .AsNoTracking()
            .FirstOrDefaultAsync(t => t.Id == id, ct);

        if (documentType is null)
            return DocumentErrors.DocumentTypeNotFound(id);

        return documentType.ToResponse();
    }
}