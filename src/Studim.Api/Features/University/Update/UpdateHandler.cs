using FluentValidation;
using Microsoft.EntityFrameworkCore;
using Studim.Api.Common.Result;
using Studim.Api.Infrastructure;

namespace Studim.Api.Features.University.Update;

public interface IUpdateUniversityHandler
{
    /// <summary>
    /// Handles the update of a university.
    /// </summary>
    Task<Result<UniversityResponse>> HandleAsync(
        long id,
        UniversityUpdateRequest request,
        CancellationToken ct);
}

public class UpdateHandler(
    IValidator<UniversityUpdateRequest> validator,
    AppDbContext dbContext) : IUpdateUniversityHandler
{
    public async Task<Result<UniversityResponse>> HandleAsync(
        long id, UniversityUpdateRequest request, CancellationToken ct)
    {
        var validationResult = await validator.ValidateAsync(request, ct);
        if (!validationResult.IsValid)
            return validationResult.ToError();

        var university = await dbContext.Universities
            .FirstOrDefaultAsync(u => u.Id == id, ct);
        if (university is null)
            return UniversityErrors.NotFound(id);

        university.Update(
            name: request.Name);
        
        await dbContext.SaveChangesAsync(ct);
        return university.ToResponse();
    }
}
