using Microsoft.EntityFrameworkCore;
using Studim.Api.Common.Extensions;
using Studim.Api.Common.Pagination;
using Studim.Api.Common.Result;
using Studim.Api.Domain;
using Studim.Api.Infrastructure;

namespace Studim.Api.Features.Invitation.GetAll;

public record GetAllInvitationsResponse(
    long Id,
    string Email,
    InvitationState State,
    UserRole Role,
    DateTime ExpiresAt,
    DateTime CreatedAt,
    DateTime? UpdatedAt);

public interface IGetAllHandler
{
    /// <summary>
    /// Gets all invitations with pagination, sorting, and filtering.
    /// </summary>
    /// <param name="pagination"></param>
    /// <param name="filter"></param>
    /// <param name="ct"></param>
    /// <returns></returns>
    Task<Result<PaginatedResponse<GetAllInvitationsResponse>>> HandleAsync(
        PaginationRequest pagination, 
        string? filter, 
        CancellationToken ct);
}

public class GetAllHandler(AppDbContext dbContext) : IGetAllHandler
{
    private static readonly InvitationSortConfiguration SortConfig = new();
    private static readonly InvitationFilterConfiguration FilterConfig = new();
    public async Task<Result<PaginatedResponse<GetAllInvitationsResponse>>> HandleAsync(
        PaginationRequest pagination, string? filter, CancellationToken ct)
        => await dbContext.Invitations
            .AsNoTracking()
            .AsQueryable()
            .ToPaginatedAsync(
                pagination,
                    SortConfig,
                    FilterConfig,
                filter, i => i.ToGetAllInvitationsResponse(), ct);
}
