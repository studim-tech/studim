using Microsoft.EntityFrameworkCore;
using Studim.Api.Common.Result;
using Studim.Api.Infrastructure;

namespace Studim.Api.Features.University.Specialization.GetById;


public record GetByIdSpecializationResponse(
    long Id,
    long UniversityId,
    string? UniversityName,
    string Name,
    DateTime CreatedAt,
    DateTime? UpdatedAt);

public interface IGetByIdSpecializationHandler
{
    /// <summary>
    /// Gets a specialization by its ID.
    /// </summary>
    Task<Result<GetByIdSpecializationResponse>> HandleAsync(long id, CancellationToken ct);
}

public class GetByIdSpecializationHandler(AppDbContext dbContext) : IGetByIdSpecializationHandler
{
    public async Task<Result<GetByIdSpecializationResponse>> HandleAsync(long id, CancellationToken ct)
    {
        var specialization = await dbContext.Specializations
            .Include(s => s.University)
            .FirstOrDefaultAsync(s => s.Id == id, ct);
        
        if (specialization is null)
            return SpecializationErrors.NotFound();

        return specialization.ToResponse();
    }
}
