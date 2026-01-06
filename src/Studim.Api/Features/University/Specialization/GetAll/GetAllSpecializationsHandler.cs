using Microsoft.EntityFrameworkCore;
using Studim.Api.Common.Result;
using Studim.Api.Infrastructure;

namespace Studim.Api.Features.University.Specialization.GetAll;

public record GetUniversitySpecializationResponse(
    long Id,
    long UniversityId,
    string Name,
    DateTime CreatedAt,
    DateTime? UpdatedAt);

public interface IGetAllSpecializationsHandler
{
    /// <summary>
    /// Gets all specializations for a specific university.
    /// </summary>
    Task<Result<IEnumerable<GetUniversitySpecializationResponse>>> HandleAsync(
        long universityId,
        CancellationToken ct);
}

public class GetAllSpecializationsHandler(AppDbContext dbContext) : IGetAllSpecializationsHandler
{
    public async Task<Result<IEnumerable<GetUniversitySpecializationResponse>>> HandleAsync(
        long universityId,
        CancellationToken ct)
    {
        var universityExists = await dbContext.Universities
            .AnyAsync(u => u.Id == universityId, ct);
        if (!universityExists)
            return UniversityErrors.NotFound();

        var specializations = await dbContext.Specializations
            .Where(s => s.UniversityId == universityId)
            .Select(s => s.ToResponse())
            .ToListAsync(ct);

        return specializations;
    }
}
