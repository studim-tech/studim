using System.Security.Claims;
using FluentValidation;
using Microsoft.EntityFrameworkCore;
using Studim.Api.Common.Extensions;
using Studim.Api.Common.Interfaces;
using Studim.Api.Common.Messaging.Events;
using Studim.Api.Common.Result;
using Studim.Api.Domain;
using Studim.Api.Features.Auth;
using Studim.Api.Features.Student;
using Studim.Api.Infrastructure;

namespace Studim.Api.Features.Document.Me.Types.Upload;

public interface IUploadHandler
{
    /// <summary>
    /// Handles the upload of document files for the current student.
    /// Creates a new Document if one doesn't exist for the type, or adds files to existing.
    /// </summary>
    Task<Result<DocumentResponse>> HandleAsync(
        ClaimsPrincipal claims,
        DocumentUploadRequest request,
        CancellationToken ct);
}

public class UploadDocumentForTypeHandler(
    IValidator<DocumentUploadRequest> validator,
    AppDbContext dbContext,
    IFileStorage fileStorage) : IUploadHandler
{
    public async Task<Result<DocumentResponse>> HandleAsync(
        ClaimsPrincipal claims,
        DocumentUploadRequest request,
        CancellationToken ct)
    {
        var userId = claims.TryGetUserId();
        if (userId is null)
            return AuthErrors.UserNotAuthorized();
        
        var validationResult = await validator.ValidateAsync(request, ct);
        if (!validationResult.IsValid)
            return validationResult.ToError();
        
        var student = await dbContext.Students
            .AsNoTracking()
            .FirstOrDefaultAsync(s => s.UserId == userId.Value, ct);
        if (student is null)
            return StudentErrors.NotFound();
        
        var document = await dbContext.Documents
                .Include(d => d.Files)
            .AsSplitQuery()
            .FirstOrDefaultAsync(d => d.StudentId == student.Id 
                                      && d.TypeId == request.TypeId, ct);
        if (document is null)
        {
            document = Domain.Document.Create(
                studentId: student.Id,
                typeId: request.TypeId);
            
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

        IList<string> blobUris = [];
        foreach (var formFile in request.Files)
        {
            await using var stream = formFile.OpenReadStream();
            var uploadResult = await fileStorage.UploadAsync(
                stream,
                formFile.FileName,
                formFile.ContentType,
                folder: $"students/{student.Id}/documents", ct);
            document.AddFile(
                fileName: uploadResult.FileName,
                contentType: uploadResult.ContentType,
                sizeInBytes: uploadResult.SizeInBytes,
                blobUri: uploadResult.BlobUri);
            blobUris.Add(uploadResult.BlobUri);
        }
        
        dbContext.OutboxMessages.Add(
            OutboxMessage.Create(
                content: new DocumentUploadedEvent(
                    DocumentId: document.Id,
                    BlobUris: blobUris,
                    TenantId: "fixed_service_tenant_1",
                    OccurredAt: DateTime.UtcNow),
                type: nameof(DocumentUploadedEvent),
                routingKey: OutboxMessage.RoutingKeys.DocumentsUploaded));
        
        await dbContext.SaveChangesAsync(ct);
        return document.ToResponse();
    }
}
