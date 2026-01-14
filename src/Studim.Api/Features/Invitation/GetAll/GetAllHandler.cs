using Microsoft.EntityFrameworkCore;
using Studim.Api.Common.Extensions;
using Studim.Api.Common.Pagination;
using Studim.Api.Common.Result;
using Studim.Api.Infrastructure;

namespace Studim.Api.Features.Invitation.GetAll;

public interface IGetAllHandler
{
    /// <summary>
    /// Gets all invitations with pagination, sorting, and filtering.
    /// </summary>
    /// <param name="pagination"></param>
    /// <param name="filter"></param>
    /// <param name="searchTerm"></param>
    /// <param name="ct"></param>
    /// <returns></returns>
    Task<Result<PaginatedResponse<InvitationListItem>>> HandleAsync(
        PaginationRequest pagination, 
        string? filter, 
        string? searchTerm,
        CancellationToken ct);
}

public class GetAllHandler(AppDbContext dbContext) : IGetAllHandler
{
    private static readonly InvitationSortConfiguration SortConfig = new();
    private static readonly InvitationFilterConfiguration FilterConfig = new();
    private static readonly InvitationSearchConfiguration SearchConfig = new();
    
    public async Task<Result<PaginatedResponse<InvitationListItem>>> HandleAsync(
        PaginationRequest pagination, string? filter, string? searchTerm, CancellationToken ct)
        => await dbContext.Invitations
            .AsNoTracking()
            .AsQueryable()
            .ToPaginatedAsync(
                pagination,
                SortConfig,
                FilterConfig,
                SearchConfig,
                filter,
                searchTerm,
                i => i.ToListItem(), ct);
}
