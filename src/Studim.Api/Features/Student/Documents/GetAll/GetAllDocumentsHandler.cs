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
    Task<Result<IEnumerable<DocumentDetailsListItem>>> HandleAsync(
        long id, CancellationToken ct);
}

public class GetAllDocumentsHandler(AppDbContext dbContext) : IGetAllDocumentsHandler
{
    public async Task<Result<IEnumerable<DocumentDetailsListItem>>> HandleAsync(
        long id, CancellationToken ct)
    {
        var studentExists = await dbContext.Students
            .AnyAsync(s => s.Id == id, ct);
        if (!studentExists)
            return StudentErrors.NotFound();
        
        var documents = await dbContext.Documents
            .AsNoTracking()
                .Include(x => x.Type)
                .Include(x => x.Files)
            .AsSplitQuery()
            .Where(d => d.Student!.Id == id)
            .Select(d => d.ToDetailsListItem())
            .ToListAsync(ct);
        
        return documents;
    }
}