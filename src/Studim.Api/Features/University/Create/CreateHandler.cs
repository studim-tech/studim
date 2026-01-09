using FluentValidation;
using Studim.Api.Common.Result;
using Studim.Api.Infrastructure;

namespace Studim.Api.Features.University.Create;

public interface ICreateHandler
{
    /// <summary>
    /// Handles the creation of a new university.
    /// </summary>
    Task<Result<UniversityResponse>> HandleAsync(
        UniversityCreateRequest request,
        CancellationToken ct);
}

public class CreateHandler(
    IValidator<UniversityCreateRequest> validator,
    AppDbContext dbContext) : ICreateHandler
{
    public async Task<Result<UniversityResponse>> HandleAsync(
        UniversityCreateRequest request, CancellationToken ct)
    {
        var validationResult = await validator.ValidateAsync(request, ct);
        if (!validationResult.IsValid)
            return validationResult.ToError();

        var university = request.ToDomain();

        dbContext.Universities.Add(university);
        await dbContext.SaveChangesAsync(ct);

        return university.ToResponse();
    }
}
