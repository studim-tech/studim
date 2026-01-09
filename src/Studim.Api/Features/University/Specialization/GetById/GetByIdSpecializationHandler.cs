using Microsoft.EntityFrameworkCore;
using Studim.Api.Common.Result;
using Studim.Api.Infrastructure;

namespace Studim.Api.Features.University.Specialization.GetById;

public interface IGetByIdSpecializationHandler
{
    /// <summary>
    /// Gets a specialization by its ID.
    /// </summary>
    Task<Result<SpecializationDetailResponse>> HandleAsync(long id, CancellationToken ct);
}

public class GetByIdSpecializationHandler(AppDbContext dbContext) : IGetByIdSpecializationHandler
{
    public async Task<Result<SpecializationDetailResponse>> HandleAsync(long id, CancellationToken ct)
    {
        var specialization = await dbContext.Specializations
            .Include(s => s.University)
            .FirstOrDefaultAsync(s => s.Id == id, ct);
        
        if (specialization is null)
            return SpecializationErrors.NotFound(id);

        return specialization.ToResponse();
    }
}
