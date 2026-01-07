using Microsoft.EntityFrameworkCore;
using Studim.Api.Common.Extensions;
using Studim.Api.Common.Pagination;
using Studim.Api.Common.Result;
using Studim.Api.Domain;
using Studim.Api.Infrastructure;

namespace Studim.Api.Features.Enrollment.GetAll;

public record EnrollmentDto(
    long Id,
    long StudentId,
    string StudentName,
    long UniversityId,
    string UniversityName,
    EnrollmentStatus Status,
    DateTime CreatedAt,
    DateTime? UpdatedAt,
    DateTime? StatusChangedAt);

public interface IGetAllHandler
{
    /// <summary>
    /// Gets all enrollments with pagination.
    /// </summary>
    /// <param name="pagination"></param>
    /// <param name="filter"></param>
    /// <param name="ct"></param>
    /// <returns></returns>
    Task<Result<PaginatedResponse<EnrollmentDto>>> HandleAsync(
        PaginationRequest pagination, 
        string? filter,
        CancellationToken ct);
}

public class GetAllHandler(AppDbContext dbContext) : IGetAllHandler
{
    private static readonly EnrollmentSortConfiguration SortConfig = new();
    private static readonly EnrollmentFilterConfiguration FilterConfig = new();
    
    public async Task<Result<PaginatedResponse<EnrollmentDto>>> HandleAsync(
        PaginationRequest pagination, string? filter, CancellationToken ct)
        => await dbContext.Enrollments
            .AsNoTracking()
                .Include(e => e.Student)
                .Include(e => e.University)
            .ToPaginatedAsync(
                pagination, 
                    SortConfig,
                    FilterConfig,
                filter, 
                e => e.ToResponse(), ct);
}
