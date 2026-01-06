using Microsoft.EntityFrameworkCore;
using Studim.Api.Common.Extensions;
using Studim.Api.Common.Pagination;
using Studim.Api.Common.Result;
using Studim.Api.Infrastructure;

namespace Studim.Api.Features.University.GetAll;

public record UniversityDto(
    long Id,
    string Name,
    DateTime CreatedAt,
    DateTime? UpdatedAt);

public interface IGetAllUniversitiesHandler
{
    /// <summary>
    /// Gets all universities with pagination.
    /// </summary>
    Task<Result<PaginatedResponse<UniversityDto>>> HandleAsync(
        PaginationRequest pagination, 
        string? filter,
        CancellationToken ct);
}

public class GetAllUniversitiesHandler(AppDbContext dbContext) : IGetAllUniversitiesHandler
{
    private static readonly UniversitySortConfiguration SortConfig = new();
    private static readonly UniversityFilterConfiguration FilterConfig = new();
    
    public async Task<Result<PaginatedResponse<UniversityDto>>> HandleAsync(
        PaginationRequest pagination, string? filter, CancellationToken ct)
        => await dbContext.Universities
            .AsNoTracking()
            .ToPaginatedAsync(
                pagination, 
                    SortConfig,
                    FilterConfig,
                filter, 
                u => u.ToResponse(), ct);
}
