using Microsoft.EntityFrameworkCore;
using Studim.Api.Common.Extensions;
using Studim.Api.Common.Pagination;
using Studim.Api.Common.Result;
using Studim.Api.Infrastructure;

namespace Studim.Api.Features.Student.GetAll;

public record GetAllStudentsResponse(
    long Id, 
    string Email,
    string FirstName, 
    string LastName);

public interface IGetAllHandler
{
    /// <summary>
    /// Gets all students with pagination.
    /// </summary>
    Task<Result<PaginatedResponse<GetAllStudentsResponse>>> HandleAsync(
        PaginationRequest pagination, 
        string? filter,
        CancellationToken ct);
}

public class GetAllHandler(AppDbContext dbContext) : IGetAllHandler
{
    private static readonly StudentSortConfiguration SortConfig = new();
    private static readonly StudentFilterConfiguration FilterConfig = new();
    public async Task<Result<PaginatedResponse<GetAllStudentsResponse>>> HandleAsync(
        PaginationRequest pagination, string? filter, CancellationToken ct = default)
        => await dbContext.Students
            .AsNoTracking()
                .Include(s => s.User)
            .ToPaginatedAsync(
                pagination, 
                    SortConfig,
                    FilterConfig,
                filter, 
                s => s.ToGetAllStudentsResponse(), ct);
    
}