using Microsoft.EntityFrameworkCore;
using Studim.Api.Common.Pagination;
using Studim.Api.Common.Result;
using Studim.Api.Infrastructure;

namespace Studim.Api.Features.Document.GetAllTypes;

public record GetAllDocumentTypesResponse(
    IReadOnlyList<DocumentTypeDetailResponse> DocumentTypes,
    PaginationMeta Pagination);

public interface IGetAllDocumentTypesHandler
{
    /// <summary>
    /// Retrieves all document types with pagination.
    /// </summary>
    Task<Result<GetAllDocumentTypesResponse>> HandleAsync(
        PaginationRequest request, CancellationToken ct);
}

public sealed class GetAllDocumentTypesHandler(AppDbContext dbContext) : IGetAllDocumentTypesHandler
{
    private static readonly DocumentTypeSortConfiguration SortConfig = new();
    
    public async Task<Result<GetAllDocumentTypesResponse>> HandleAsync(
        PaginationRequest request, CancellationToken ct)
    {
        var result = await dbContext.DocumentTypes
            .AsNoTracking()
            .ToPaginatedAsync(request, SortConfig, t => t.ToDocumentTypeDetailResponse(), ct);
        
        return new GetAllDocumentTypesResponse(result.Items, result.Pagination);
    }
}
