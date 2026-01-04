using Microsoft.EntityFrameworkCore;
using Studim.Api.Common.Extensions;
using Studim.Api.Common.Pagination;
using Studim.Api.Common.Result;
using Studim.Api.Domain;
using Studim.Api.Infrastructure;

namespace Studim.Api.Features.Invitation.GetAllInvitations;

public record GetAllInvitationsResponse(
    long Id,
    string Email,
    InvitationState State,
    UserRole Role,
    DateTime ExpiresAt,
    DateTime CreatedAt,
    DateTime? UpdatedAt);

public interface IGetAllInvitationsHandler
{
    /// <summary>
    /// Retrieves all invitations with pagination and filtering.
    /// </summary>
    Task<Result<PaginatedResponse<GetAllInvitationsResponse>>> HandleAsync(
        PaginationRequest pagination, string? filter, CancellationToken ct);
}

public class GetAllInvitationsHandler(AppDbContext dbContext) : IGetAllInvitationsHandler
{
    private static readonly InvitationSortConfiguration SortConfig = new();
    private static readonly InvitationFilterConfiguration FilterConfig = new();

    public async Task<Result<PaginatedResponse<GetAllInvitationsResponse>>> HandleAsync(
        PaginationRequest pagination, string? filter, CancellationToken ct)
    {
        var result = await dbContext.Invitations
            .AsNoTracking()
            .AsQueryable()
            .ToPaginatedAsync(
                pagination,
                SortConfig,
                FilterConfig,
                filter, i => i.ToGetAllInvitationsResponse(), ct);

        return result;
    }
}
