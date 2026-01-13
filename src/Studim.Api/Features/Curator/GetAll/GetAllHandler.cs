using Microsoft.EntityFrameworkCore;
using Studim.Api.Common.Extensions;
using Studim.Api.Common.Pagination;
using Studim.Api.Common.Result;
using Studim.Api.Infrastructure;

namespace Studim.Api.Features.Curator.GetAll;

public interface IGetAllHandler
{
    /// <summary>
    /// Gets all curators with pagination.
    /// </summary>
    Task<Result<PaginatedResponse<CuratorListItem>>> HandleAsync(
        PaginationRequest pagination, 
        string? filter,
        CancellationToken ct);
}

public class GetAllHandler(AppDbContext dbContext) : IGetAllHandler
{
    private static readonly CuratorSortConfiguration SortConfig = new();
    private static readonly CuratorFilterConfiguration FilterConfig = new();
    public async Task<Result<PaginatedResponse<CuratorListItem>>> HandleAsync(
        PaginationRequest pagination, string? filter, CancellationToken ct = default)  
        => await dbContext.Curators
            .AsNoTracking()
                .Include(x => x.User)
            .ToPaginatedAsync(
                pagination, 
                    SortConfig,
                    FilterConfig,
                filter,
                c => c.ToListItem(), ct);
}
