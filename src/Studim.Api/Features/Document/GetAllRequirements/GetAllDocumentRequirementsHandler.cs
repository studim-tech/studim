using Microsoft.EntityFrameworkCore;
using Studim.Api.Common.Extensions;
using Studim.Api.Common.Pagination;
using Studim.Api.Common.Result;
using Studim.Api.Domain;
using Studim.Api.Infrastructure;

namespace Studim.Api.Features.Document.GetAllRequirements;

public record GetAllDocumentRequirementsResponse(
    long Id,
    StudentStatus RequiredForStatus,
    bool IsMandatory,
    bool IsRequiredPhysicalCopy,
    DateOnly? DeadlineAt,
    DateTime CreatedAt,
    DateTime? UpdatedAt);

public interface IGetAllDocumentRequirementsHandler
{
    /// <summary>
    /// Retrieves all document requirements with pagination.
    /// </summary>
    Task<Result<PaginatedResponse<GetAllDocumentRequirementsResponse>>> HandleAsync(
        PaginationRequest request,
        string? filter,
        CancellationToken ct);
}

public class GetAllDocumentRequirementsHandler(AppDbContext dbContext) : IGetAllDocumentRequirementsHandler
{
    private static readonly DocumentRequirementSortConfiguration SortConfig = new();
    private static readonly DocumentRequirementFilterConfiguration FilterConfig = new();
    
    public async Task<Result<PaginatedResponse<GetAllDocumentRequirementsResponse>>> HandleAsync(
        PaginationRequest request, string? filter, CancellationToken ct)
    {
        var result = await dbContext.DocumentRequirements
            .AsNoTracking()
            .AsQueryable()
            .ToPaginatedAsync(
                request,
                SortConfig,
                FilterConfig,
                filter, r => r.ToGetAllDocumentRequirementsResponse(), ct);

        return result;
    }
}
