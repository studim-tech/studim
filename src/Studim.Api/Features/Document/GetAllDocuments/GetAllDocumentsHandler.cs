using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Studim.Api.Common.Pagination;
using Studim.Api.Common.Result;
using Studim.Api.Domain;
using Studim.Api.Features.Document.GetAllRequirements;
using Studim.Api.Infrastructure;

namespace Studim.Api.Features.Document.GetAllDocuments;

#region DTOs

public record GetAllDocumentsFilter(
    [FromQuery] long? StudentId = null,
    [FromQuery] long? RequirementId = null,
    [FromQuery] DocumentState? State = null);

public record DocumentBlobSummary(
    long Id,
    string FileName,
    string ContentType,
    long SizeInBytes,
    DateTime UploadedAt);

public record GetAllDocumentsResponse(
    long Id,
    long StudentId,
    string? StudentFirstName,
    string? StudentLastName,
    long RequirementId,
    DocumentTypeResponse? DocumentType,
    DocumentState State,
    bool IsMandatory,
    bool IsRequiredPhysicalCopy,
    int BlobCount,
    IReadOnlyList<DocumentBlobSummary> Blobs,
    DateTime CreatedAt,
    DateTime? UpdatedAt,
    DateTime? StateChangedAt);

#endregion

#region Sort Configuration

public class StudentDocumentSortConfiguration : SortConfiguration<StudentDocument>
{
    protected override void Configure()
    {
        MapSort("state", d => d.State);
        MapSort("createdAt", d => d.CreatedAt);
        MapSort("studentId", d => d.StudentId);
        SetDefaultSort("createdAt", SortDirection.Desc);
    }
}

#endregion

public interface IGetAllDocumentsHandler
{
    /// <summary>
    /// Retrieves all student documents with pagination and filtering.
    /// </summary>
    Task<Result<PaginatedResponse<GetAllDocumentsResponse>>> HandleAsync(
        PaginationRequest pagination,
        GetAllDocumentsFilter filter,
        CancellationToken ct);
}

public class GetAllDocumentsHandler(AppDbContext dbContext) : IGetAllDocumentsHandler
{
    private static readonly StudentDocumentSortConfiguration SortConfig = new();

    public async Task<Result<PaginatedResponse<GetAllDocumentsResponse>>> HandleAsync(
        PaginationRequest pagination,
        GetAllDocumentsFilter filter,
        CancellationToken ct)
    {
        var query = dbContext.StudentDocuments
            .AsNoTracking()
            .Include(d => d.Student)
            .Include(d => d.DocumentRequirement)
                .ThenInclude(r => r!.DocumentType)
            .Include(d => d.Blobs)
            .AsQueryable();

        // Apply filters
        if (filter.StudentId.HasValue)
            query = query.Where(d => d.StudentId == filter.StudentId.Value);

        if (filter.RequirementId.HasValue)
            query = query.Where(d => d.DocumentRequirementId == filter.RequirementId.Value);

        if (filter.State.HasValue)
            query = query.Where(d => d.State == filter.State.Value);

        var result = await query.ToPaginatedAsync(
            pagination,
            SortConfig,
            d => d.ToGetAllDocumentsResponse(),
            ct);

        return result;
    }
}
