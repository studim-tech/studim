using FluentValidation;
using Microsoft.EntityFrameworkCore;
using Studim.Api.Common.Result;
using Studim.Api.Infrastructure;

namespace Studim.Api.Features.University.Specialization.Create;

public record CreateUniversitySpecializationRequest(
    string Name);

public record CreateUniversitySpecializationResponse(
    long Id,
    long UniversityId,
    string Name,
    DateTime CreatedAt);

public interface ICreateSpecializationHandler
{
    /// <summary>
    /// Handles the creation of a new specialization for a university.
    /// </summary>
    Task<Result<CreateUniversitySpecializationResponse>> HandleAsync(
        long universityId,
        CreateUniversitySpecializationRequest request,
        CancellationToken ct);
}

public class CreateSpecializationHandler(
    IValidator<CreateUniversitySpecializationRequest> validator,
    AppDbContext dbContext) : ICreateSpecializationHandler
{
    public async Task<Result<CreateUniversitySpecializationResponse>> HandleAsync(
        long universityId, CreateUniversitySpecializationRequest request, CancellationToken ct)
    {
        var validationResult = await validator.ValidateAsync(request, ct);
        if (!validationResult.IsValid)
            return validationResult.ToError();

        var university = await dbContext.Universities
            .FindAsync([universityId], ct);
        if (university is null)
            return UniversityErrors.NotFound();

        var specialization = request.ToDomain(universityId);

        dbContext.Specializations.Add(specialization);
        await dbContext.SaveChangesAsync(ct);

        return specialization.ToResponse();
    }
}
