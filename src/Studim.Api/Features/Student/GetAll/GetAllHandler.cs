using Microsoft.EntityFrameworkCore;
using Studim.Api.Common.Extensions;
using Studim.Api.Common.Pagination;
using Studim.Api.Common.Result;
using Studim.Api.Infrastructure;

namespace Studim.Api.Features.Student.GetAll;

public interface IGetAllHandler
{
    /// <summary>
    /// Gets all students with pagination.
    /// </summary>
    Task<Result<PaginatedResponse<StudentListItem>>> HandleAsync(
        PaginationRequest pagination, 
        string? filter,
        string? searchTerm,
        CancellationToken ct);
}

public class GetAllHandler(AppDbContext dbContext) : IGetAllHandler
{
    private static readonly StudentSortConfiguration SortConfig = new();
    private static readonly StudentFilterConfiguration FilterConfig = new();
    private static readonly StudentSearchConfiguration SearchConfig = new();
    
    public async Task<Result<PaginatedResponse<StudentListItem>>> HandleAsync(
        PaginationRequest pagination, string? filter, string? searchTerm, CancellationToken ct = default)
        => await dbContext.Students
            .AsNoTracking()
                .Include(s => s.User)
                .Include(s => s.Curator)
                .Include(s => s.Contacts)
                .Include(s => s.Addresses)
            .ToPaginatedAsync(
                pagination, 
                    SortConfig,
                    FilterConfig,
                    SearchConfig,
                filter,
                searchTerm,
                s => s.ToListItem(), ct);
}