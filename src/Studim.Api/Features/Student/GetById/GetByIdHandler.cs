using Microsoft.EntityFrameworkCore;
using Studim.Api.Common.Result;
using Studim.Api.Infrastructure;

namespace Studim.Api.Features.Student.GetById;

public interface IGetByIdHandler
{
    /// <summary>
    /// Gets a student by ID.
    /// </summary>
    /// <param name="id"></param>
    /// <param name="ct"></param>
    /// <returns></returns>
    Task<Result<StudentDetailResponse>> HandleAsync(
        long id, CancellationToken ct);
}

public class GetByIdHandler(AppDbContext dbContext) : IGetByIdHandler
{
    public async Task<Result<StudentDetailResponse>> HandleAsync(long id, CancellationToken ct)
    {
        var student = await dbContext.Students
            .AsNoTracking()
                .Include(x => x.User)
                .Include(x => x.Curator)
                .Include(x => x.Contacts)
            .AsSplitQuery()
            .FirstOrDefaultAsync(s => s.Id == id, ct);
        if (student is null)
            return StudentErrors.NotFound();

        return student.ToDetailResponse();
    }
}
