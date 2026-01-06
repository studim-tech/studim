using Microsoft.EntityFrameworkCore;
using Studim.Api.Common.Extensions;
using Studim.Api.Common.Pagination;
using Studim.Api.Common.Result;
using Studim.Api.Domain;
using Studim.Api.Infrastructure;

namespace Studim.Api.Features.Address.GetAll;

public record AddressDto(
    long Id,
    AddressType Type,
    string Street,
    string City,
    string State,
    string ZipCode,
    string Country);

public interface IGetAllHandler
{
    /// <summary>
    /// Gets all student addresses with pagination.
    /// </summary>
    /// <param name="pagination"></param>
    /// <param name="filter"></param>
    /// <param name="ct"></param>
    /// <returns></returns>
    Task<Result<PaginatedResponse<AddressDto>>> HandleAsync(
        PaginationRequest pagination, 
        string? filter,
        CancellationToken ct);
}

public class GetAllHandler(AppDbContext dbContext) : IGetAllHandler
{
    private static readonly AddressSortConfiguration SortConfig = new();
    private static readonly AddressFilterConfiguration FilterConfig = new();
    public async Task<Result<PaginatedResponse<AddressDto>>> HandleAsync(
        PaginationRequest pagination, string? filter, CancellationToken ct)
        => await dbContext.Addresses
            .AsNoTracking()
            .ToPaginatedAsync(
                pagination, 
                    SortConfig,
                    FilterConfig,
                filter, 
                a => a.ToResponse(), ct);
    
}