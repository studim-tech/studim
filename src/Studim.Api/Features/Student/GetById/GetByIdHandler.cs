using Microsoft.EntityFrameworkCore;
using Studim.Api.Common.Result;
using Studim.Api.Infrastructure;

namespace Studim.Api.Features.Student.GetById;

public record GetByIdResponse(
    long Id, 
    string FirstName, 
    string LastName);

public interface IGetByIdHandler
{
    /// <summary>
    /// Gets a student by ID.
    /// </summary>
    /// <param name="id"></param>
    /// <param name="ct"></param>
    /// <returns></returns>
    Task<Result<GetByIdResponse>> HandleAsync(
        long id, CancellationToken ct);
}

public class GetByIdHandler(AppDbContext dbContext) : IGetByIdHandler
{
    public async Task<Result<GetByIdResponse>> HandleAsync(long id, CancellationToken ct)
    {
        var student = await dbContext.Students
            .AsNoTracking()
            .FirstOrDefaultAsync(s => s.Id == id, ct);
        
        if (student is null)
            return StudentErrors.NotFound();

        return student.ToGetStudentResponse();
    }
}
