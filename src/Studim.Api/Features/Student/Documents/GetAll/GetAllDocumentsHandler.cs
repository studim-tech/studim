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
    /// Get all documents for a student
    /// </summary>
    Task<Result<IEnumerable<DocumentListItem>>> HandleAsync(
        long id, CancellationToken ct);
}

public class GetAllDocumentsHandler(AppDbContext dbContext) : IGetAllDocumentsHandler
{
    public async Task<Result<IEnumerable<DocumentListItem>>> HandleAsync(
        long id, CancellationToken ct)
    {
        var documents = await dbContext.Documents
            .AsNoTracking()
            .Where(d => d.Student!.Id == id)
            .Select(d => d.ToListItem())
            .ToListAsync(ct);
        return documents;
    }
}