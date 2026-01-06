using FluentValidation;
using Microsoft.EntityFrameworkCore;
using Studim.Api.Common.Result;
using Studim.Api.Infrastructure;

namespace Studim.Api.Features.University.Create;

public record CreateUniversityRequest(
    string Name);

public record CreateUniversityResponse(
    long Id,
    string Name,
    DateTime CreatedAt);

public interface ICreateUniversityHandler
{
    /// <summary>
    /// Handles the creation of a new university.
    /// </summary>
    Task<Result<CreateUniversityResponse>> HandleAsync(
        CreateUniversityRequest request,
        CancellationToken ct);
}

public class CreateUniversityHandler(
    IValidator<CreateUniversityRequest> validator,
    AppDbContext dbContext) : ICreateUniversityHandler
{
    public async Task<Result<CreateUniversityResponse>> HandleAsync(
        CreateUniversityRequest request, CancellationToken ct)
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
