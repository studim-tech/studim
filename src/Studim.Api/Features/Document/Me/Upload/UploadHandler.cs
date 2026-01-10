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

namespace Studim.Api.Features.Document.Me.Upload;

public interface IUploadHandler
{
    /// <summary>
    /// Handles the upload of a document for the current student
    /// </summary>
    /// <param name="claims"></param>
    /// <param name="request"></param>
    /// <param name="ct"></param>
    /// <returns></returns>
    Task<Result<DocumentResponse>> HandleAsync(
        ClaimsPrincipal claims,
        DocumentUploadRequest request,
        CancellationToken ct);
}

public class UploadHandler(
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
        
        await using var stream = request.File.OpenReadStream();
        var uploadResult = await fileStorage.UploadAsync(
            stream,
            request.File.FileName,
            request.File.ContentType,
            folder: $"students/{student.Id}/documents", ct);
        
        var document = Domain.Document.Create(
            studentId: student.Id,
            typeId: request.TypeId,
            fileName: uploadResult.FileName,
            contentType: uploadResult.ContentType,
            sizeInBytes: uploadResult.SizeInBytes,
            blobUri: uploadResult.BlobUri);
        
        dbContext.Documents.Add(document);
        dbContext.OutboxMessages.Add(
            OutboxMessage.Create(
                content: new DocumentUploadedEvent(
                    DocumentId: document.Id,
                    BlobUri: document.BlobUri,
                    
                    // For now it fixed tenant id, in future we can extend invitation with tenant info
                    TenantId: "fixed_service_tenant_1",
                    OccurredAt:  DateTime.UtcNow),
                type: nameof(DocumentUploadedEvent)));
        
        await dbContext.SaveChangesAsync(ct);
        return document.ToResponse();
    }
}
