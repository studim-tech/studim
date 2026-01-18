using Microsoft.EntityFrameworkCore;
using Studim.Api.Common.Extensions;
using Studim.Api.Common.Pagination;
using Studim.Api.Common.Result;
using Studim.Api.Infrastructure;

namespace Studim.Api.Features.Document.GetAll;

public interface IGetAllHandler
{
    /// <summary>
    /// Retrieves all documents with pagination and filtering.
    /// </summary>
    Task<Result<PaginatedResponse<DocumentListItem>>> HandleAsync(
        PaginationRequest pagination, 
        string? filter, 
        string? searchTerm, 
        CancellationToken ct);
}

public class GetAllHandler(AppDbContext dbContext) : IGetAllHandler
{
    private static readonly DocumentSortConfiguration SortConfig = new();
    private static readonly DocumentFilterConfiguration FilterConfig = new();
    private static readonly DocumentSearchConfiguration SearchConfig = new();
    
    public async Task<Result<PaginatedResponse<DocumentListItem>>> HandleAsync(
        PaginationRequest pagination, string? filter, string? searchTerm, CancellationToken ct)
        => await dbContext.Documents
            .AsNoTracking()
                .Include(d => d.Student)
                .Include(d => d.Type)
                .Include(d => d.Files)
            .AsSplitQuery()
            .ToPaginatedAsync(
                pagination,
                    SortConfig,
                    FilterConfig,
                    SearchConfig,
                filter,
                searchTerm,
                d => d.ToListItem(), ct);
}
