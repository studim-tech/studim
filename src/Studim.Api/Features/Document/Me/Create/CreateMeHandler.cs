using System.Security.Claims;
using Microsoft.EntityFrameworkCore;
using Studim.Api.Common.Extensions;
using Studim.Api.Common.Interfaces;
using Studim.Api.Common.Result;
using Studim.Api.Features.Auth;
using Studim.Api.Features.DocumentType;
using Studim.Api.Features.Student;
using Studim.Api.Infrastructure;

namespace Studim.Api.Features.Document.Me.Create;

public interface ICreateMeHandler
{
    /// <summary>
    /// Submit or update document for the current user
    /// </summary>
    /// <param name="claims"></param>
    /// <param name="request"></param>
    /// <param name="ct"></param>
    /// <returns></returns>
    Task<Result<DocumentResponse>> HandleAsync(
        ClaimsPrincipal claims,
        CreateDocumentRequest request,
        CancellationToken ct);
}

public class CreateMeHandler(
    IFileStorage fileStorage,
    AppDbContext dbContext) : ICreateMeHandler
{
    public async Task<Result<DocumentResponse>> HandleAsync(
        ClaimsPrincipal claims,
        CreateDocumentRequest request,
        CancellationToken ct)
    {
        var userId = claims.TryGetUserId();
        if (userId is null)
            return AuthErrors.UserNotAuthorized();
        
        var student = await dbContext.Students
            .FirstOrDefaultAsync(s => s.UserId == userId, ct);
        if (student is null)
            return StudentErrors.NotFound();

        var documentType = await dbContext.DocumentTypes
            .FirstOrDefaultAsync(dt => dt.Id == request.TypeId, ct);
        if (documentType is null)
            return DocumentTypeErrors.NotFound(request.TypeId);

        var document = await dbContext.Documents
                .Include(d => d.Files)
            .AsSplitQuery()
            .FirstOrDefaultAsync(d => d.StudentId == student.Id && 
                                      d.TypeId == request.TypeId, ct);
        if (document is null)
        {
            document = Domain.Document.Create(student.Id, request.TypeId);
            dbContext.Documents.Add(document);
            await dbContext.SaveChangesAsync(ct); 
        }
        else
        {
            var oldBlobUris = document.ClearFiles();
            foreach (var blobUri in oldBlobUris)
            {
                await fileStorage.DeleteAsync(blobUri, ct);
            }
        }

        foreach (var file in request.Files)
        {
            var fileUploaded = await fileStorage.UploadAsync(
                file.OpenReadStream(),
                file.FileName,
                file.ContentType,
                folder: $"documents/{document.Id}",
                ct);
            
            document.AddFile(file.FileName, file.ContentType, file.Length, fileUploaded.BlobUri);
        }

        await dbContext.SaveChangesAsync(ct);
        return await document.ToResponseAsync(fileStorage, ct);
    }
}
