using Studim.Api.Infrastructure;
using Microsoft.EntityFrameworkCore;

namespace Studim.Api.Features.Student.Get;

public record GetStudentResponse(
    long Id, string FirstName, string LastName);

public record GetAllStudentsResponse(
    IEnumerable<GetStudentResponse> Students);

public interface IGetStudentHandler
{
    /// <summary>
    /// Get student by Id
    /// </summary>
    /// <param name="id"></param>
    /// <param name="cancellationToken"></param>
    /// <returns></returns>
    Task<GetStudentResponse?> GetById(long id, CancellationToken cancellationToken);
    
    /// <summary>
    /// Get all students
    /// </summary>
    /// <param name="cancellationToken"></param>
    /// <returns></returns>
    Task<GetAllStudentsResponse> GetAll(CancellationToken cancellationToken);
}

public class GetStudentHandler(AppDbContext dbContext) : IGetStudentHandler
{
    public async Task<GetStudentResponse?> GetById(long id, CancellationToken cancellationToken)
    {
        var student = await dbContext.Students
            .AsNoTracking()
            .FirstOrDefaultAsync(s => s.Id == id, cancellationToken);

        return student?.ToGetResponse();
    }

    public async Task<GetAllStudentsResponse> GetAll(CancellationToken cancellationToken)
    {
        var students = await dbContext.Students
            .AsNoTracking()
            .ToListAsync(cancellationToken);

        return students.ToGetResponse();
    }
}
