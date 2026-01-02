using FluentValidation;
using Microsoft.EntityFrameworkCore;
using Studim.Api.Common.Result;
using Studim.Api.Domain;
using Studim.Api.Infrastructure;

namespace Studim.Api.Features.Student.UploadDocument;

public record UploadStudentDocumentResponse(
    long Id,
    long RequirementId,
    DocumentState State,
    IReadOnlyList<DocumentBlobResponse> Blobs,
    DateTime CreatedAt);

public interface IUploadStudentDocumentHandler
{
    /// <summary>
    /// Uploads documents for a student based on the specified requirement.
    /// </summary>
    Task<Result<UploadStudentDocumentResponse>> HandleAsync(
        long studentId,
        long requirementId,
        IFormFileCollection files,
        CancellationToken ct);
}

public class UploadStudentDocumentHandler(
    IValidator<IFormFileCollection> fileValidator,
    AppDbContext dbContext) : IUploadStudentDocumentHandler
{
    public async Task<Result<UploadStudentDocumentResponse>> HandleAsync(
        long studentId, long requirementId, IFormFileCollection files, CancellationToken ct)
    {
        var validationResult = await fileValidator.ValidateAsync(files, ct);
        if (!validationResult.IsValid)
            return validationResult.ToError();

        var requirementExists = await dbContext.DocumentRequirements
            .AnyAsync(r => r.Id == requirementId, ct);
        if (!requirementExists)
            return StudentErrors.DocumentRequirementNotFound(requirementId);

        var student = await dbContext.Students
            .Include(s => s.Documents.Where(d => d.DocumentRequirementId == requirementId))
                .ThenInclude(d => d.Blobs)
            .FirstOrDefaultAsync(s => s.Id == studentId, ct);
        if (student is null)
            return StudentErrors.NotFound(studentId);

        var document = student.GetOrCreateDocument(requirementId);
        foreach (var file in files)
        {
            // var blobUri = await SaveFileAsync(file, studentId, requirementId, ct);
            document.AddBlob(file.FileName, file.ContentType, file.Length, blobUri: "https://example.com/blob-uri");
        }

        await dbContext.SaveChangesAsync(ct);
        return document.ToUploadStudentDocumentResponse();
    }
}
