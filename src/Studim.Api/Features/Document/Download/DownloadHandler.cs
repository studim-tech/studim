using Microsoft.EntityFrameworkCore;
using Studim.Api.Common.Interfaces;
using Studim.Api.Common.Result;
using Studim.Api.Infrastructure;

namespace Studim.Api.Features.Document.Download;

public interface IDownloadHandler
{
    /// <summary>
    /// Gets a presigned download URL for a document file.
    /// </summary>
    Task<Result<DocumentFileDownloadResponse>> HandleAsync(long fileId, CancellationToken ct);
}

public class DownloadHandler(
    AppDbContext dbContext,
    IFileStorage fileStorage) : IDownloadHandler
{
    public async Task<Result<DocumentFileDownloadResponse>> HandleAsync(long fileId, CancellationToken ct)
    {
        var file = await dbContext.DocumentFiles
            .AsNoTracking()
            .FirstOrDefaultAsync(f => f.Id == fileId, ct);

        if (file is null)
            return DocumentErrors.FileNotFound(fileId);

        var downloadUrl = await fileStorage.GetPresignedUrlAsync(
            file.BlobUri,
            TimeSpan.FromMinutes(15),
            ct);

        return new DocumentFileDownloadResponse(
            file.Id,
            file.FileName,
            file.ContentType,
            file.SizeInBytes,
            downloadUrl);
    }
}
