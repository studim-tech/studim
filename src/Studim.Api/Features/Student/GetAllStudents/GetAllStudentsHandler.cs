using Studim.Api.Common.Pagination;
using Studim.Api.Infrastructure;
using Microsoft.EntityFrameworkCore;
using Studim.Api.Common.Result;

namespace Studim.Api.Features.Student.GetAllStudents;

public record GetAllStudentsResponse(
    long Id, string Email, string FirstName, string LastName);

public record GetAllStudentsPaginatedResponse(
    IReadOnlyList<GetAllStudentsResponse> Students,
    PaginationMeta Pagination);

public interface IGetAllStudentsHandler
{
    /// <summary>
    /// Gets all students with pagination.
    /// </summary>
    Task<Result<GetAllStudentsPaginatedResponse>> HandleAsync(
        PaginationRequest pagination, 
        string? filter,
        CancellationToken ct);
}

public class GetAllStudentsHandler(AppDbContext dbContext) : IGetAllStudentsHandler
{
    private static readonly StudentSortConfiguration SortConfig = new();
    private static readonly StudentFilterConfiguration FilterConfig = new();
    
    public async Task<Result<GetAllStudentsPaginatedResponse>> HandleAsync(
        PaginationRequest pagination, string? filter, CancellationToken ct = default)
    {
        var result = await dbContext.Students
            .AsNoTracking()
            .ToPaginatedAsync(
                pagination, 
                SortConfig,
                FilterConfig,
                filter,
                s => s.ToGetAllStudentsResponse(), ct);

        return result.ToGetAllStudentsPaginatedResponse();
    }
}
