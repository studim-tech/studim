using Microsoft.EntityFrameworkCore;
using Studim.Api.Common.Interfaces;
using Studim.Api.Common.Result;
using Studim.Api.Infrastructure;

namespace Studim.Api.Features.Document.File.Create;

public interface ICreateFileHandler
{
    Task<Result<DocumentResponse>> HandleAsync(
        long documentId,
        DocumentFileUploadRequest request,
        CancellationToken ct);
}

public class CreateFileHandler(
    IFileStorage fileStorage,
    AppDbContext dbContext) : ICreateFileHandler
{
    public async Task<Result<DocumentResponse>> HandleAsync(
        long documentId,
        DocumentFileUploadRequest request,
        CancellationToken ct)
    {
        var document = await dbContext.Documents
                .Include(d => d.Files)
            .AsSplitQuery()
            .FirstOrDefaultAsync(d => d.Id == documentId, ct);
        if (document is null)
            return DocumentErrors.NotFound(documentId);

        foreach (var file in request.Files)
        {
            var fileUploaded = await fileStorage.UploadAsync(
                file.OpenReadStream(),
                file.FileName,
                file.ContentType,
                folder: $"documents/{documentId}",
                ct);
            
            document.AddFile(file.FileName, file.ContentType, file.Length, fileUploaded.BlobUri);
        }

        await dbContext.SaveChangesAsync(ct);
        return await document.ToResponseAsync(fileStorage, ct);
    }
}