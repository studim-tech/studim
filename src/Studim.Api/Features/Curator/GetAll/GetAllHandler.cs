using Microsoft.EntityFrameworkCore;
using Studim.Api.Common.Extensions;
using Studim.Api.Common.Pagination;
using Studim.Api.Common.Result;
using Studim.Api.Infrastructure;

namespace Studim.Api.Features.Curator.GetAll;

public record GetAllResponse(
    long Id, 
    string FirstName, 
    string LastName,
    DateTime CreatedAt,
    DateTime? UpdatedAt);

public interface IGetAllHandler
{
    /// <summary>
    /// Gets all curators with pagination.
    /// </summary>
    Task<Result<PaginatedResponse<GetAllResponse>>> HandleAsync(
        PaginationRequest pagination, 
        string? filter,
        CancellationToken ct);
}

public class GetAllHandler(AppDbContext dbContext) : IGetAllHandler
{
    private static readonly CuratorSortConfiguration SortConfig = new();
    private static readonly CuratorFilterConfiguration FilterConfig = new();
    public async Task<Result<PaginatedResponse<GetAllResponse>>> HandleAsync(
        PaginationRequest pagination, string? filter, CancellationToken ct = default)  
        => await dbContext.Curators
            .AsNoTracking()
            .ToPaginatedAsync(
                pagination, 
                    SortConfig,
                    FilterConfig,
                filter,
                c => c.ToResponse(), ct);
}
