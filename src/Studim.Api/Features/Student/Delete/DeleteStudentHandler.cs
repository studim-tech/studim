using Studim.Api.Common;
using Studim.Api.Infrastructure;
using Microsoft.EntityFrameworkCore;

namespace Studim.Api.Features.Student.Delete;

public interface IDeleteStudentHandler
{
    /// <summary>
    /// Deletes an existing student.
    /// </summary>
    /// <param name="id"></param>
    /// <param name="ct"></param>
    /// <returns></returns>
    Task<Result> Handle(long id, CancellationToken ct);
}

public class DeleteStudentHandler(AppDbContext dbContext) : IDeleteStudentHandler
{
    public async Task<Result> Handle(long id, CancellationToken ct)
    {
        var student = await dbContext.Students
            .FirstOrDefaultAsync(s => s.Id == id, ct);

        if (student is null)
            return StudentErrors.NotFound(id);

        student.Delete();
        await dbContext.SaveChangesAsync(ct);
        
        return Result.Success();
    }
}
