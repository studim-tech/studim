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
    
    public async Task<Result<PaginatedResponse<StudentListItem>>> HandleAsync(
        PaginationRequest pagination, string? filter, string? searchTerm, CancellationToken ct = default)
    {
        IQueryable<Domain.Student> query = dbContext.Students
            .AsNoTracking()
            .Include(s => s.User);
        
        if (!string.IsNullOrWhiteSpace(searchTerm))
        {
            var search = searchTerm.Trim();
            query = query.Where(s => 
                s.FirstName.Contains(search) ||
                s.LastName.Contains(search) ||
                s.User!.Email.Contains(search));
        }

        return await query.ToPaginatedAsync(
            pagination, 
            SortConfig,
            FilterConfig,
            filter, 
            s => s.ToListItem(), 
            ct);
    }
}