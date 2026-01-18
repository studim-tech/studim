using FluentValidation;
using Microsoft.EntityFrameworkCore;
using Studim.Api.Common.Interfaces;
using Studim.Api.Common.Messaging.Events;
using Studim.Api.Common.Result;
using Studim.Api.Domain;
using Studim.Api.Features.Document;
using Studim.Api.Infrastructure;

namespace Studim.Api.Features.Student.Documents.Upload;

public interface IUploadDocumentsHandler
{
    /// <summary>
    /// Handles the upload of document files for a specific student (by curator).
    /// Creates a new Document if one doesn't exist for the type, or replaces existing files.
    /// </summary>
    Task<Result<DocumentResponse>> HandleAsync(
        long studentId,
        DocumentUploadRequest request,
        CancellationToken ct);
}

public class UploadDocumentsHandler(
    IValidator<DocumentUploadRequest> validator,
    AppDbContext dbContext,
    IFileStorage fileStorage) : IUploadDocumentsHandler
{
    public async Task<Result<DocumentResponse>> HandleAsync(
        long studentId,
        DocumentUploadRequest request,
        CancellationToken ct)
    {
        var validationResult = await validator.ValidateAsync(request, ct);
        if (!validationResult.IsValid)
            return validationResult.ToError();
        
        var studentExists = await dbContext.Students
            .AnyAsync(s => s.Id == studentId, ct);
        if (!studentExists)
            return StudentErrors.NotFound();
        
        var document = await dbContext.Documents
                .Include(d => d.Files)
            .AsSplitQuery()
            .FirstOrDefaultAsync(d => d.StudentId == studentId && 
                                      d.TypeId == request.TypeId, ct);
        if (document is null)
        {
            document = Domain.Document.Create(
                studentId: studentId,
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
                folder: $"students/{studentId}/documents", ct);
            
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
