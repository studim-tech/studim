using Studim.Api.Common;
using Studim.Api.Infrastructure;
using Microsoft.EntityFrameworkCore;

namespace Studim.Api.Features.Student.Get;

public record GetStudentResponse(
    long Id, string Email, string FirstName, string LastName);

public record GetAllStudentsResponse(
    IEnumerable<GetStudentResponse> Students);

public interface IGetStudentHandler
{
    Task<Result<GetStudentResponse>> GetByIdAsync(long id, CancellationToken ct = default);
    Task<Result<GetAllStudentsResponse>> GetAllAsync(CancellationToken ct = default);
}

public class GetStudentHandler(AppDbContext dbContext) : IGetStudentHandler
{
    public async Task<Result<GetStudentResponse>> GetByIdAsync(long id, CancellationToken ct = default)
    {
        var student = await dbContext.Students
            .AsNoTracking()
            .FirstOrDefaultAsync(s => s.Id == id, ct);

        if (student is null)
            return StudentErrors.NotFound(id);

        return student.ToGetResponse();
    }

    public async Task<Result<GetAllStudentsResponse>> GetAllAsync(CancellationToken ct = default)
    {
        var students = await dbContext.Students
            .AsNoTracking()
            .ToListAsync(ct);

        return students.ToGetResponse();
    }
}
