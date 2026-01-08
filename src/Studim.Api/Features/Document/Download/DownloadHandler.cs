using Microsoft.EntityFrameworkCore;
using Studim.Api.Common.Interfaces;
using Studim.Api.Common.Result;
using Studim.Api.Infrastructure;

namespace Studim.Api.Features.Document.Download;

public interface IDownloadHandler
{
    /// <summary>
    /// Gets a presigned download URL for a document.
    /// </summary>
    Task<Result<DocumentDownloadResponse>> HandleAsync(long documentId, CancellationToken ct);
}

public class DownloadHandler(
    AppDbContext dbContext,
    IFileStorage fileStorage) : IDownloadHandler
{
    public async Task<Result<DocumentDownloadResponse>> HandleAsync(long documentId, CancellationToken ct)
    {
        var document = await dbContext.Documents
            .AsNoTracking()
            .FirstOrDefaultAsync(d => d.Id == documentId, ct);

        if (document is null)
            return DocumentErrors.DocumentNotFound(documentId);

        var downloadUrl = await fileStorage.GetPresignedUrlAsync(
            document.BlobUri,
            TimeSpan.FromMinutes(15),
            ct);

        return new DocumentDownloadResponse(
            document.Id,
            document.FileName,
            document.ContentType,
            document.SizeInBytes,
            downloadUrl);
    }
}
