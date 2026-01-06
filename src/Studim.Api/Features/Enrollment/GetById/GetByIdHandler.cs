using Studim.Api.Common.Result;
using Studim.Api.Domain;
using Studim.Api.Infrastructure;

namespace Studim.Api.Features.Enrollment.GetById;

public record GetByIdEnrollmentResponse(
    long Id,
    long StudentId,
    long UniversityId,
    EnrollmentStatus Status,
    DateTime CreatedAt,
    DateTime? UpdatedAt,
    DateTime? StatusChangedAt);

public interface IGetByIdHandler
{
    /// <summary>
    /// Gets an enrollment by its ID.
    /// </summary>
    /// <param name="id"></param>
    /// <param name="ct"></param>
    /// <returns></returns>
    Task<Result<GetByIdEnrollmentResponse>> HandleAsync(long id, CancellationToken ct);
}

public class GetByIdHandler(AppDbContext dbContext) : IGetByIdHandler
{
    public async Task<Result<GetByIdEnrollmentResponse>> HandleAsync(long id, CancellationToken ct)
    {
        var enrollment = await dbContext.Enrollments.FindAsync([id], ct);
        if (enrollment is null)
            return EnrollmentErrors.NotFound();

        return enrollment.ToResponse();
    }
}
