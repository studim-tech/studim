using Microsoft.EntityFrameworkCore;
using Studim.Api.Common.Pagination;
using Studim.Api.Common.Result;
using Studim.Api.Domain;
using Studim.Api.Infrastructure;

namespace Studim.Api.Features.Document.GetAllRequirements;

public record GetAllDocumentRequirementsResponse(
    long Id,
    DocumentTypeResponse? DocumentType,
    StudentStatus RequiredForStatus,
    bool IsMandatory,
    bool IsRequiredPhysicalCopy,
    DateOnly? DeadlineAt,
    DateTime CreatedAt,
    DateTime? UpdatedAt);

public class DocumentRequirementSortConfiguration : SortConfiguration<DocumentRequirement>
{
    protected override void Configure()
    {
        MapSort("status", r => r.RequiredForStatus);
        MapSort("mandatory", r => r.IsMandatory);
        MapSort("createdAt", r => r.CreatedAt);
        SetDefaultSort("status");
    }
}

public interface IGetAllDocumentRequirementsHandler
{
    /// <summary>
    /// Retrieves all document requirements with pagination.
    /// </summary>
    Task<Result<PaginatedResponse<GetAllDocumentRequirementsResponse>>> HandleAsync(
        PaginationRequest request,
        StudentStatus? statusFilter,
        CancellationToken ct);
}

public class GetAllDocumentRequirementsHandler(AppDbContext dbContext) : IGetAllDocumentRequirementsHandler
{
    private static readonly DocumentRequirementSortConfiguration SortConfig = new();

    public async Task<Result<PaginatedResponse<GetAllDocumentRequirementsResponse>>> HandleAsync(
        PaginationRequest request,
        StudentStatus? statusFilter,
        CancellationToken ct)
    {
        var query = dbContext.DocumentRequirements
            .AsNoTracking()
            .Include(r => r.DocumentType)
            .AsQueryable();

        if (statusFilter.HasValue)
            query = query.Where(r => r.RequiredForStatus == statusFilter.Value);

        var result = await query.ToPaginatedAsync(
            request,
            SortConfig,
            r => r.ToGetAllDocumentRequirementsResponse(),
            ct);

        return result;
    }
}
