using Studim.Api.Infrastructure;
using Microsoft.EntityFrameworkCore;
using Studim.Api.Common.Result;

namespace Studim.Api.Features.Student.GetStudent;

public record GetStudentResponse(
    long Id, string Email, string FirstName, string LastName);

public interface IGetStudentHandler
{
    /// <summary>
    /// Gets a student by ID.
    /// </summary>
    Task<Result<GetStudentResponse>> HandleAsync(long id, CancellationToken ct = default);
}

public class GetStudentHandler(AppDbContext dbContext) : IGetStudentHandler
{
    public async Task<Result<GetStudentResponse>> HandleAsync(long id, CancellationToken ct)
    {
        var student = await dbContext.Students
            .AsNoTracking()
            .FirstOrDefaultAsync(s => s.Id == id, ct);

        if (student is null)
            return StudentErrors.NotFound(id);

        return student.ToGetStudentResponse();
    }
}
