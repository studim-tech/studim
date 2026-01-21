using Microsoft.EntityFrameworkCore;
using Studim.Api.Common.Result;
using Studim.Api.Infrastructure;

namespace Studim.Api.Features.DocumentType.GetById;

public interface IGetByIdHandler
{
    Task<Result<DocumentTypeResponse>> HandleAsync(
        long id, CancellationToken ct);
}

public class GetByIdHandler(AppDbContext dbContext) : IGetByIdHandler
{
    public async Task<Result<DocumentTypeResponse>> HandleAsync(long id, CancellationToken ct)
    {
        var documentType = await dbContext.DocumentTypes
            .AsNoTracking()
            .FirstOrDefaultAsync(t => t.Id == id, ct);

        if (documentType is null)
            return DocumentTypeErrors.NotFound(id);

        return documentType.ToResponse();
    }
}
