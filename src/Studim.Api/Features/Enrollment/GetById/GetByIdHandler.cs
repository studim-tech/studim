using Microsoft.EntityFrameworkCore;
using Studim.Api.Common.Result;
using Studim.Api.Infrastructure;

namespace Studim.Api.Features.Enrollment.GetById;

public interface IGetByIdHandler
{
    /// <summary>
    /// Gets an enrollment by its ID.
    /// </summary>
    /// <param name="id"></param>
    /// <param name="ct"></param>
    /// <returns></returns>
    Task<Result<EnrollmentDetailResponse>> HandleAsync(long id, CancellationToken ct);
}

public class GetByIdHandler(AppDbContext dbContext) : IGetByIdHandler
{
    public async Task<Result<EnrollmentDetailResponse>> HandleAsync(long id, CancellationToken ct)
    {
        var enrollment = await dbContext.Enrollments
            .Include(e => e.Specialization)
                .ThenInclude(s => s!.University)
            .FirstOrDefaultAsync(e => e.Id == id, ct);
        if (enrollment is null)
            return EnrollmentErrors.NotFound(id);

        return enrollment.ToDetailResponse();
    }
}
