using Microsoft.EntityFrameworkCore;
using Studim.Api.Common.Extensions;
using Studim.Api.Common.Pagination;
using Studim.Api.Common.Result;
using Studim.Api.Infrastructure;

namespace Studim.Api.Features.Document.Type.GetAll;

public interface IGetAllTypesHandler
{
    /// <summary>
    /// Retrieves all document types with pagination.
    /// </summary>
    Task<Result<PaginatedResponse<DocumentTypeListItem>>> HandleAsync(
        PaginationRequest request, 
        string? filter,
        string? searchTerm,
        CancellationToken ct);
}

public sealed class GetAllTypesHandler(AppDbContext dbContext) : IGetAllTypesHandler
{
    private static readonly TypeSortConfiguration SortConfig = new();
    private static readonly TypeFilterConfiguration FilterConfig = new();
    private static readonly TypeSearchConfiguration SearchConfig = new();
    public async Task<Result<PaginatedResponse<DocumentTypeListItem>>> HandleAsync(
        PaginationRequest request, 
        string? filter,
        string? searchTerm,
        CancellationToken ct)
        => await dbContext.DocumentTypes
            .AsNoTracking()
            .ToPaginatedAsync(
                request, 
                    SortConfig, 
                    FilterConfig,
                    SearchConfig,
                filter, 
                searchTerm,
                t => t.ToListItem(), ct);
}
