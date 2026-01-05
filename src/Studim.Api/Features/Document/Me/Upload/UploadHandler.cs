using System.Security.Claims;
using FluentValidation;
using Studim.Api.Common.Extensions;
using Studim.Api.Common.Interfaces;
using Studim.Api.Common.Result;
using Studim.Api.Infrastructure;

namespace Studim.Api.Features.Document.Me.Upload;

public record UploadRequest(
    long TypeId,
    IFormFile File);

public record UploadResponse(
    long Id,
    long StudentId,
    long TypeId,
    string FileName,
    string ContentType,
    long SizeInBytes,
    Domain.DocumentState State,
    DateTime CreatedAt);

public interface IUploadHandler
{
    /// <summary>
    /// Uploads a new document for the current student.
    /// </summary>
    Task<Result<UploadResponse>> HandleAsync(
        ClaimsPrincipal claims,
        UploadRequest request,
        CancellationToken ct);
}

public class UploadHandler(
    IValidator<UploadRequest> validator,
    AppDbContext dbContext,
    IFileStorage fileStorage) : IUploadHandler
{
    public async Task<Result<UploadResponse>> HandleAsync(
        ClaimsPrincipal claims,
        UploadRequest request,
        CancellationToken ct)
    {
        var validationResult = await validator.ValidateAsync(request, ct);
        if (!validationResult.IsValid)
            return validationResult.ToError();

        var studentId = claims.TryGetStudentId();
        if (studentId is null)
            return DocumentErrors.StudentNotFound();
        
        await using var stream = request.File.OpenReadStream();
        var uploadResult = await fileStorage.UploadAsync(
            stream,
            request.File.FileName,
            request.File.ContentType,
            folder: $"students/{studentId.Value}/documents", ct);
        
        var document = Domain.Document.Create(
            studentId: studentId.Value,
            typeId: request.TypeId,
            fileName: uploadResult.FileName,
            contentType: uploadResult.ContentType,
            sizeInBytes: uploadResult.SizeInBytes,
            blobUri: uploadResult.BlobUri);
        
        dbContext.Documents.Add(document);
        await dbContext.SaveChangesAsync(ct);
        return document.ToResponse();
    }
}
