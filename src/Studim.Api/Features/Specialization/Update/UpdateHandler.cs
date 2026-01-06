using FluentValidation;
using Microsoft.EntityFrameworkCore;
using Studim.Api.Common.Result;
using Studim.Api.Infrastructure;

namespace Studim.Api.Features.Specialization.Update;

public record UpdateSpecializationRequest(
    string? Name);

public record UpdateSpecializationResponse(
    long Id,
    long UniversityId,
    string Name,
    DateTime CreatedAt,
    DateTime? UpdatedAt);

public interface IUpdateHandler
{
    /// <summary>
    /// Handles the update of a specialization.
    /// </summary>
    Task<Result<UpdateSpecializationResponse>> HandleAsync(
        long id,
        UpdateSpecializationRequest request,
        CancellationToken ct);
}

public class UpdateHandler(
    IValidator<UpdateSpecializationRequest> validator,
    AppDbContext dbContext) : IUpdateHandler
{
    public async Task<Result<UpdateSpecializationResponse>> HandleAsync(
        long id, UpdateSpecializationRequest request, CancellationToken ct)
    {
        var validationResult = await validator.ValidateAsync(request, ct);
        if (!validationResult.IsValid)
            return validationResult.ToError();

        var specialization = await dbContext.Specializations
            .FirstOrDefaultAsync(s => s.Id == id, ct);
        if (specialization is null)
            return SpecializationErrors.NotFound();

        specialization.Update(name: request.Name);
        
        await dbContext.SaveChangesAsync(ct);
        return specialization.ToUpdateResponse();
    }
}
