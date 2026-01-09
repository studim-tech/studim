using FluentValidation;
using Microsoft.EntityFrameworkCore;
using Studim.Api.Common.Result;
using Studim.Api.Infrastructure;

namespace Studim.Api.Features.University.Specialization.Create;

public interface ICreateSpecializationHandler
{
    /// <summary>
    /// Handles the creation of a new specialization for a university.
    /// </summary>
    Task<Result<SpecializationResponse>> HandleAsync(
        long universityId,
        SpecializationCreateRequest request,
        CancellationToken ct);
}

public class CreateSpecializationHandler(
    IValidator<SpecializationCreateRequest> validator,
    AppDbContext dbContext) : ICreateSpecializationHandler
{
    public async Task<Result<SpecializationResponse>> HandleAsync(
        long universityId, SpecializationCreateRequest request, CancellationToken ct)
    {
        var validationResult = await validator.ValidateAsync(request, ct);
        if (!validationResult.IsValid)
            return validationResult.ToError();

        var university = await dbContext.Universities
            .FindAsync([universityId], ct);
        if (university is null)
            return UniversityErrors.NotFound(universityId);

        var specialization = request.ToDomain(universityId);

        dbContext.Specializations.Add(specialization);
        await dbContext.SaveChangesAsync(ct);

        return specialization.ToResponse();
    }
}
