using Microsoft.EntityFrameworkCore;
using Studim.Api.Common.Interfaces;
using Studim.Api.Common.Result;
using Studim.Api.Infrastructure;

namespace Studim.Api.Features.Document.File.GetAll;

public interface IGetAllFilesHandler
{
    /// <summary>
    /// Gets all files for a specific document with download URLs.
    /// </summary>
    Task<Result<IReadOnlyList<DocumentFileResponse>>> HandleAsync(
        long documentId, CancellationToken ct);
}

public class GetAllFilesHandler(
    AppDbContext dbContext,
    IFileStorage fileStorage) : IGetAllFilesHandler
{
    public async Task<Result<IReadOnlyList<DocumentFileResponse>>> HandleAsync(
        long documentId, 
        CancellationToken ct)
    {
        var document = await dbContext.Documents
            .AsNoTracking()
            .Include(d => d.Files)
            .AsSplitQuery()
            .FirstOrDefaultAsync(d => d.Id == documentId, ct);
        if (document is null)
            return DocumentErrors.NotFound(documentId);
        
        var files = new List<DocumentFileResponse>();
        foreach (var file in document.Files)
        {
            files.Add(await file.ToResponseAsync(fileStorage, ct));
        }
        
        return files;
    }
}
