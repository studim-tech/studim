using Microsoft.EntityFrameworkCore;
using Studim.Api.Common.Extensions;
using Studim.Api.Common.Pagination;
using Studim.Api.Common.Result;
using Studim.Api.Infrastructure;

namespace Studim.Api.Features.Enrollment.GetAll;

public interface IGetAllHandler
{
    /// <summary>
    /// Gets all enrollments with pagination.
    /// </summary>
    /// <param name="pagination"></param>
    /// <param name="filter"></param>
    /// <param name="searchTerm"></param>
    /// <param name="ct"></param>
    /// <returns></returns>
    Task<Result<PaginatedResponse<EnrollmentListItem>>> HandleAsync(
        PaginationRequest pagination, 
        string? filter,
        string? searchTerm,
        CancellationToken ct);
}

public class GetAllHandler(AppDbContext dbContext) : IGetAllHandler
{
    private static readonly EnrollmentSortConfiguration SortConfig = new();
    private static readonly EnrollmentFilterConfiguration FilterConfig = new();
    private static readonly EnrollmentSearchConfiguration SearchConfig = new();
    
    public async Task<Result<PaginatedResponse<EnrollmentListItem>>> HandleAsync(
        PaginationRequest pagination, string? filter, string? searchTerm, CancellationToken ct)
        => await dbContext.Enrollments
            .AsNoTracking()
                .Include(e => e.Student)
                .Include(e => e.Specialization)
            .ToPaginatedAsync(
                pagination, 
                SortConfig,
                FilterConfig,
                SearchConfig,
                filter,
                searchTerm,
                e => e.ToListItem(), ct);
}
