using System.Security.Claims;
using FluentValidation;
using Microsoft.AspNetCore.Authentication;
using Microsoft.EntityFrameworkCore;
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
    /// Handles the upload of a document for the current student
    /// </summary>
    /// <param name="claims"></param>
    /// <param name="request"></param>
    /// <param name="ct"></param>
    /// <returns></returns>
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
        var userId = claims.TryGetUserId();
        if (userId is null)
            return AuthErrors.UserNotFound();
        
        var validationResult = await validator.ValidateAsync(request, ct);
        if (!validationResult.IsValid)
            return validationResult.ToError();
        
        var student = await dbContext.Students
            .AsNoTracking()
            .FirstOrDefaultAsync(s => s.UserId == userId.Value, ct);
        if (student is null)
            return DocumentErrors.StudentNotFound();
        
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
        await dbContext.SaveChangesAsync(ct);
        return document.ToResponse();
    }
}
