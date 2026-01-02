using Microsoft.EntityFrameworkCore;
using Studim.Api.Common.Extensions;
using Studim.Api.Common.Pagination;
using Studim.Api.Common.Result;
using Studim.Api.Infrastructure;

namespace Studim.Api.Features.Document.GetAllTypes;

public record GetDocumentTypeResponse(
    long Id,
    string Name,
    string Code,
    string? Description,
    DateTime CreatedAt,
    DateTime? UpdatedAt);

public interface IGetAllDocumentTypesHandler
{
    /// <summary>
    /// Retrieves all document types with pagination.
    /// </summary>
    Task<Result<PaginatedResponse<GetDocumentTypeResponse>>> HandleAsync(
        PaginationRequest request, string? filter, CancellationToken ct);
}

public sealed class GetAllDocumentTypesHandler(AppDbContext dbContext) : IGetAllDocumentTypesHandler
{
    private static readonly DocumentTypeSortConfiguration SortConfig = new();
    private static readonly DocumentTypeFilterConfiguration FilterConfig = new();
    
    public async Task<Result<PaginatedResponse<GetDocumentTypeResponse>>> HandleAsync(
        PaginationRequest request, string? filter, CancellationToken ct)
    {
        var result = await dbContext.DocumentTypes
            .AsNoTracking()
            .ToPaginatedAsync(
                request, 
                SortConfig, 
                FilterConfig, 
                filter, t => t.ToDocumentTypeDetailResponse(), ct);
        return result;
    }
}
