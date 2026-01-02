using Microsoft.EntityFrameworkCore;
using Studim.Api.Common.Result;
using Studim.Api.Domain;
using Studim.Api.Infrastructure;

namespace Studim.Api.Features.Student.GetDocuments;

public record StudentDocumentBlobResponse(
    long Id,
    string FileName,
    string ContentType,
    long SizeInBytes,
    string BlobUri,
    DateTime UploadedAt);

public record StudentDocumentResponse(
    long Id,
    long RequirementId,
    string? DocumentTypeName,
    string? DocumentTypeCode,
    DocumentState State,
    bool IsMandatory,
    bool IsRequiredPhysicalCopy,
    DateOnly? DeadlineAt,
    IReadOnlyList<StudentDocumentBlobResponse> Blobs,
    DateTime CreatedAt,
    DateTime? UpdatedAt);

public record GetStudentDocumentsResponse(
    IReadOnlyList<StudentDocumentResponse> Documents);

public interface IGetStudentDocumentsHandler
{
    /// <summary>
    /// Retrieves all documents associated with a specific student.
    /// </summary>
    Task<Result<GetStudentDocumentsResponse>> HandleAsync(
        long studentId, CancellationToken ct);
}

public class GetStudentDocumentsHandler(AppDbContext dbContext) : IGetStudentDocumentsHandler
{
    public async Task<Result<GetStudentDocumentsResponse>> HandleAsync(
        long studentId, CancellationToken ct)
    {
        var studentExists = await dbContext.Students
            .AnyAsync(s => s.Id == studentId, ct);
        if (!studentExists)
            return StudentErrors.NotFound(studentId);

        var documents = await dbContext.StudentDocuments
            .AsNoTracking()
            .Include(d => d.DocumentRequirement)
                .ThenInclude(r => r!.DocumentType)
            .Include(d => d.Blobs)
            .Where(d => d.StudentId == studentId)
            .OrderBy(d => d.DocumentRequirement!.RequiredForStatus)
            .ThenBy(d => d.CreatedAt)
            .ToListAsync(ct);

        return documents.ToGetStudentDocumentsResponse();
    }
}
