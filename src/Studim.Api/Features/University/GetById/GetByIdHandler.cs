using Studim.Api.Common.Result;
using Studim.Api.Infrastructure;

namespace Studim.Api.Features.University.GetById;

public interface IGetByIdHandler
{
    /// <summary>
    /// Gets a university by its ID.
    /// </summary>
    Task<Result<UniversityResponse>> HandleAsync(long id, CancellationToken ct);
}

public class GetByIdHandler(AppDbContext dbContext) : IGetByIdHandler
{
    public async Task<Result<UniversityResponse>> HandleAsync(long id, CancellationToken ct)
    {
        var university = await dbContext.Universities.FindAsync([id], ct);
        if (university is null)
            return UniversityErrors.NotFound(id);

        return university.ToResponse();
    }
}
