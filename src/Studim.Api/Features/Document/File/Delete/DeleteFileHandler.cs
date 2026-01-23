using System.Security.Claims;
using Microsoft.EntityFrameworkCore;
using Studim.Api.Common.Extensions;
using Studim.Api.Common.Interfaces;
using Studim.Api.Common.Result;
using Studim.Api.Features.Auth;
using Studim.Api.Infrastructure;

namespace Studim.Api.Features.Document.File.Delete;

public interface IDeleteFileHandler
{
    Task<Result> HandleAsync(
        ClaimsPrincipal claims,
        long documentId,
        long fileId,
        CancellationToken ct);
}

public class DeleteFileHandler(
    AppDbContext dbContext,
    IFileStorage fileStorage) : IDeleteFileHandler
{
    public async Task<Result> HandleAsync(
        ClaimsPrincipal claims,
        long documentId,
        long fileId,
        CancellationToken ct)
    {
        var userId = claims.TryGetUserId();
        if (userId is null)
            return AuthErrors.UserNotAuthorized();
        
        var document = await dbContext.Documents
                .Include(d => d.Files)
            .AsSplitQuery()
            .FirstOrDefaultAsync(d => d.Id == documentId, ct);
        if (document is null)
            return DocumentErrors.NotFound(documentId);
        
        var blobUri = document.RemoveFile(fileId);
        if (blobUri is null)
            return DocumentErrors.FileNotFound(fileId);
        
        if(!document.Files.Any())
            dbContext.Documents.Remove(document);
        
        await fileStorage.DeleteAsync(blobUri, ct);
        await dbContext.SaveChangesAsync(ct);
        return Result.Success();
    }
}
