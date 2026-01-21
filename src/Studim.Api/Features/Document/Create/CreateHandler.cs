using System.Security.Claims;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Studim.Api.Common.Extensions;
using Studim.Api.Common.Interfaces;
using Studim.Api.Common.Result;
using Studim.Api.Features.Auth;
using Studim.Api.Features.DocumentType;
using Studim.Api.Features.Student;
using Studim.Api.Infrastructure;

namespace Studim.Api.Features.Document.Create;

public interface ICreateHandler
{
    Task<Result<DocumentResponse>> HandleAsync(
        ClaimsPrincipal claims,
        CreateDocumentDetailedRequest detailedRequest,
        CancellationToken ct);
}

public class CreateHandler(
    IFileStorage fileStorage,
    AppDbContext dbContext) : ICreateHandler
{
    public async Task<Result<DocumentResponse>> HandleAsync(
        ClaimsPrincipal claims,
        CreateDocumentDetailedRequest detailedRequest,
        CancellationToken ct)
    {
        var userId = claims.TryGetUserId();
        if (userId is null)
            return AuthErrors.UserNotAuthorized();
        
        var student = await dbContext.Students
            .AsNoTracking()
            .FirstOrDefaultAsync(s => s.Id == detailedRequest.StudentId, ct);
        if (student is null)
            return StudentErrors.NotFound();

        var documentType = await dbContext.DocumentTypes
            .FirstOrDefaultAsync(dt => dt.Id == detailedRequest.TypeId, ct);
        if (documentType is null)
            return DocumentTypeErrors.NotFound(detailedRequest.TypeId);

        var existingDocument = await dbContext.Documents
            .FirstOrDefaultAsync(d => d.StudentId == userId && 
                                      d.TypeId == detailedRequest.TypeId, ct);
        if (existingDocument is not null)
            return DocumentErrors.DocumentAlreadyExists(documentType.Code);
        
        var document = Domain.Document.Create(student.Id, detailedRequest.TypeId, detailedRequest.State);
        dbContext.Documents.Add(document);
        
        await dbContext.SaveChangesAsync(ct);

        foreach (var file in detailedRequest.Files)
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
        
        var createdDocument = await dbContext.Documents
            .AsNoTracking()
                .Include(d => d.Files)
            .AsSplitQuery()
            .FirstAsync(d => d.Id == document.Id, ct);
        return await createdDocument.ToResponseAsync(fileStorage, ct);
    }
}
