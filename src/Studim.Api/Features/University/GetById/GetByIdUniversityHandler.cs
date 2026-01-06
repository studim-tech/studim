using Studim.Api.Common.Result;
using Studim.Api.Infrastructure;

namespace Studim.Api.Features.University.GetById;

public record GetByIdUniversityResponse(
    long Id,
    string Name,
    DateTime CreatedAt,
    DateTime? UpdatedAt);

public interface IGetByIdUniversityHandler
{
    /// <summary>
    /// Gets a university by its ID.
    /// </summary>
    Task<Result<GetByIdUniversityResponse>> HandleAsync(long id, CancellationToken ct);
}

public class GetByIdUniversityHandler(AppDbContext dbContext) : IGetByIdUniversityHandler
{
    public async Task<Result<GetByIdUniversityResponse>> HandleAsync(long id, CancellationToken ct)
    {
        var university = await dbContext.Universities.FindAsync([id], ct);
        if (university is null)
            return UniversityErrors.NotFound();

        return university.ToResponse();
    }
}
