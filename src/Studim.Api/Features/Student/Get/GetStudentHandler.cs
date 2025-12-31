using Studim.Api.Common.Pagination;
using Studim.Api.Infrastructure;
using Microsoft.EntityFrameworkCore;
using Studim.Api.Common.Result;

namespace Studim.Api.Features.Student.Get;

public record GetStudentResponse(
    long Id, string Email, string FirstName, string LastName);

public record GetAllStudentsResponse(
    IReadOnlyList<GetStudentResponse> Students,
    PaginationMeta Pagination);

public interface IGetStudentHandler
{
    /// <summary>
    /// Gets a student by ID.
    /// </summary>
    /// <param name="id"></param>
    /// <param name="ct"></param>
    /// <returns></returns>
    Task<Result<GetStudentResponse>> GetByIdAsync(
        long id, CancellationToken ct = default);
    
    /// <summary>
    /// Gets all students with pagination.
    /// </summary>
    /// <param name="pagination"></param>
    /// <param name="ct"></param>
    /// <returns></returns>
    Task<Result<GetAllStudentsResponse>> GetAllAsync(
        PaginationRequest pagination, 
        CancellationToken ct);
}

public class GetStudentHandler(AppDbContext dbContext) : IGetStudentHandler
{
    private static readonly StudentSortConfiguration SortConfig = new();

    public async Task<Result<GetStudentResponse>> GetByIdAsync(long id, CancellationToken ct)
    {
        var student = await dbContext.Students
            .AsNoTracking()
            .FirstOrDefaultAsync(s => s.Id == id, ct);

        if (student is null)
            return StudentErrors.NotFound(id);

        return student.ToGetResponse();
    }

    public async Task<Result<GetAllStudentsResponse>> GetAllAsync(PaginationRequest pagination, CancellationToken ct = default)
    {
        var result = await dbContext.Students
            .AsNoTracking()
            .ToPaginatedAsync(pagination, SortConfig, s => s.ToGetResponse(), ct);

        return new GetAllStudentsResponse(result.Items, result.Pagination);
    }
}
