using Studim.Api.Common.Pagination;
using Studim.Api.Infrastructure;
using Microsoft.EntityFrameworkCore;
using Studim.Api.Common.Extensions;
using Studim.Api.Common.Result;

namespace Studim.Api.Features.Curator.GetAllCurators;

public record GetAllCuratorsResponse(
    long Id, 
    string FirstName, 
    string LastName,
    DateTime CreatedAt,
    DateTime? UpdatedAt);

public interface IGetAllCuratorsHandler
{
    /// <summary>
    /// Gets all curators with pagination.
    /// </summary>
    Task<Result<PaginatedResponse<GetAllCuratorsResponse>>> HandleAsync(
        PaginationRequest pagination, 
        string? filter,
        CancellationToken ct);
}

public class GetAllCuratorsHandler(AppDbContext dbContext) : IGetAllCuratorsHandler
{
    private static readonly CuratorSortConfiguration SortConfig = new();
    private static readonly CuratorFilterConfiguration FilterConfig = new();
    
    public async Task<Result<PaginatedResponse<GetAllCuratorsResponse>>> HandleAsync(
        PaginationRequest pagination, string? filter, CancellationToken ct = default)
    {
        var result = await dbContext.Curators
            .AsNoTracking()
            .ToPaginatedAsync(
                pagination, 
                SortConfig,
                FilterConfig,
                filter,
                c => c.ToGetAllCuratorsResponse(), ct);

        return result;
    }
}
