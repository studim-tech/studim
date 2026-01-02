using Microsoft.EntityFrameworkCore;
using Studim.Api.Common.Extensions;
using Studim.Api.Common.Pagination;
using Studim.Api.Common.Result;
using Studim.Api.Domain;
using Studim.Api.Infrastructure;

namespace Studim.Api.Features.Document.GetAllDocuments;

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
    DocumentState State,
    bool IsMandatory,
    bool IsRequiredPhysicalCopy,
    int BlobCount,
    IReadOnlyList<DocumentBlobSummary> Blobs,
    DateTime CreatedAt,
    DateTime? UpdatedAt,
    DateTime? StateChangedAt);

public interface IGetAllDocumentsHandler
{
    /// <summary>
    /// Retrieves all student documents with pagination and filtering.
    /// </summary>
    Task<Result<PaginatedResponse<GetAllDocumentsResponse>>> HandleAsync(
        PaginationRequest pagination, string? filter, CancellationToken ct);
}

public class GetAllDocumentsHandler(AppDbContext dbContext) : IGetAllDocumentsHandler
{
    private static readonly StudentDocumentSortConfiguration SortConfig = new();
    private static readonly StudentDocumentFilterConfiguration FilterConfig = new();

    public async Task<Result<PaginatedResponse<GetAllDocumentsResponse>>> HandleAsync(
        PaginationRequest pagination, string? filter, CancellationToken ct)
    {
        var result = await dbContext.StudentDocuments
            .AsNoTracking()
                .Include(d => d.Student)
                .Include(d => d.DocumentRequirement)
                .Include(d => d.Blobs)
            .AsQueryable()
            .ToPaginatedAsync(
                pagination,
                SortConfig,
                FilterConfig,
                filter, d => d.ToGetAllDocumentsResponse(), ct);

        return result;
    }
}
