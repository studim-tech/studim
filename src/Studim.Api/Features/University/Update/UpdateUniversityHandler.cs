using FluentValidation;
using Microsoft.EntityFrameworkCore;
using Studim.Api.Common.Result;
using Studim.Api.Infrastructure;

namespace Studim.Api.Features.University.Update;

public record UpdateUniversityRequest(
    string? Name);

public record UpdateUniversityResponse(
    long Id,
    string Name,
    DateTime CreatedAt,
    DateTime? UpdatedAt);

public interface IUpdateUniversityHandler
{
    /// <summary>
    /// Handles the update of a university.
    /// </summary>
    Task<Result<UpdateUniversityResponse>> HandleAsync(
        long id,
        UpdateUniversityRequest request,
        CancellationToken ct);
}

public class UpdateUniversityHandler(
    IValidator<UpdateUniversityRequest> validator,
    AppDbContext dbContext) : IUpdateUniversityHandler
{
    public async Task<Result<UpdateUniversityResponse>> HandleAsync(
        long id, UpdateUniversityRequest request, CancellationToken ct)
    {
        var validationResult = await validator.ValidateAsync(request, ct);
        if (!validationResult.IsValid)
            return validationResult.ToError();

        var university = await dbContext.Universities
            .FirstOrDefaultAsync(u => u.Id == id, ct);
        if (university is null)
            return UniversityErrors.NotFound();

        university.Update(
            name: request.Name);
        
        await dbContext.SaveChangesAsync(ct);
        return university.ToUpdateResponse();
    }
}
