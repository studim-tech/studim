using Microsoft.EntityFrameworkCore;
using Studim.Api.Common.Extensions;
using Studim.Api.Common.Pagination;
using Studim.Api.Common.Result;
using Studim.Api.Infrastructure;

namespace Studim.Api.Features.Address.GetAll;

public interface IGetAllHandler
{
    /// <summary>
    /// Gets all student addresses with pagination.
    /// </summary>
    /// <param name="pagination"></param>
    /// <param name="filter"></param>
    /// <param name="searchTerm"></param>
    /// <param name="ct"></param>
    /// <returns></returns>
    Task<Result<PaginatedResponse<AddressListItem>>> HandleAsync(
        PaginationRequest pagination, 
        string? filter,
        string? searchTerm,
        CancellationToken ct);
}

public class GetAllHandler(AppDbContext dbContext) : IGetAllHandler
{
    private static readonly AddressSortConfiguration SortConfig = new();
    private static readonly AddressFilterConfiguration FilterConfig = new();
    private static readonly AddressSearchConfiguration SearchConfig = new();
    
    public async Task<Result<PaginatedResponse<AddressListItem>>> HandleAsync(
        PaginationRequest pagination, string? filter, string? searchTerm, CancellationToken ct)
        => await dbContext.Addresses
            .AsNoTracking()
            .ToPaginatedAsync(
                pagination, 
                SortConfig,
                FilterConfig,
                SearchConfig,
                filter,
                searchTerm,
                a => a.ToListItem(), ct);
}