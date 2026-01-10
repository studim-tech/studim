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
        PaginationRequest pagination, string? filter, CancellationToken ct);
}

public class GetAllHandler(AppDbContext dbContext) : IGetAllHandler
{
    private static readonly DocumentSortConfiguration SortConfig = new();
    private static readonly DocumentFilterConfiguration FilterConfig = new();
    
    public async Task<Result<PaginatedResponse<DocumentListItem>>> HandleAsync(
        PaginationRequest pagination, string? filter, CancellationToken ct)
    {
        var query = dbContext.Documents
            .AsNoTracking()
                .Include(d => d.Student)
                .Include(d => d.Type)
                .Include(d => d.Files);
        
        return await query.ToPaginatedAsync(
            pagination,
            SortConfig,
            FilterConfig,
            filter, 
            d => d.ToListItem(), ct);
    }
}
