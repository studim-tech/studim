using Microsoft.EntityFrameworkCore;
using Studim.Api.Common.Extensions;
using Studim.Api.Common.Pagination;
using Studim.Api.Common.Result;
using Studim.Api.Infrastructure;

namespace Studim.Api.Features.University.GetAll;

public interface IGetAllUniversitiesHandler
{
    /// <summary>
    /// Gets all universities with pagination.
    /// </summary>
    Task<Result<PaginatedResponse<UniversityListItem>>> HandleAsync(
        PaginationRequest pagination, 
        string? filter,
        string? searchTerm,
        CancellationToken ct);
}

public class GetAllHandler(AppDbContext dbContext) : IGetAllUniversitiesHandler
{
    private static readonly UniversitySortConfiguration SortConfig = new();
    private static readonly UniversityFilterConfiguration FilterConfig = new();
    private static readonly UniversitySearchConfiguration SearchConfig = new();
    
    public async Task<Result<PaginatedResponse<UniversityListItem>>> HandleAsync(
        PaginationRequest pagination, string? filter, string? searchTerm, CancellationToken ct)
        => await dbContext.Universities
            .AsNoTracking()
            .ToPaginatedAsync(
                pagination, 
                SortConfig,
                FilterConfig,
                SearchConfig,
                filter,
                searchTerm,
                u => u.ToListItem(), ct);
}
