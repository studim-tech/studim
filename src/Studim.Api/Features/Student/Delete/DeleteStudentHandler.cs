using Studim.Api.Infrastructure;
using Microsoft.EntityFrameworkCore;

namespace Studim.Api.Features.Student.Delete;

public interface IDeleteStudentHandler
{
    Task<bool> Handle(long id, CancellationToken cancellationToken);
}

public class DeleteStudentHandler(AppDbContext dbContext) : IDeleteStudentHandler
{
    public async Task<bool> Handle(long id, CancellationToken cancellationToken)
    {
        var student = await dbContext.Students
            .FirstOrDefaultAsync(s => s.Id == id, cancellationToken);

        if (student is null)
            return false;

        dbContext.Students.Remove(student);
        await dbContext.SaveChangesAsync(cancellationToken);

        return true;
    }
}
