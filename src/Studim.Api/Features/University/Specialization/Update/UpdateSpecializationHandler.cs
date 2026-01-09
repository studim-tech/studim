using FluentValidation;
using Microsoft.EntityFrameworkCore;
using Studim.Api.Common.Result;
using Studim.Api.Infrastructure;

namespace Studim.Api.Features.University.Specialization.Update;

public interface IUpdateSpecializationHandler
{
    /// <summary>
    /// Handles the update of a specialization.
    /// </summary>
    Task<Result<SpecializationResponse>> HandleAsync(
        long id,
        SpecializationUpdateRequest request,
        CancellationToken ct);
}

public class UpdateSpecializationHandler(
    IValidator<SpecializationUpdateRequest> validator,
    AppDbContext dbContext) : IUpdateSpecializationHandler
{
    public async Task<Result<SpecializationResponse>> HandleAsync(
        long id, SpecializationUpdateRequest request, CancellationToken ct)
    {
        var validationResult = await validator.ValidateAsync(request, ct);
        if (!validationResult.IsValid)
            return validationResult.ToError();

        var specialization = await dbContext.Specializations
            .FirstOrDefaultAsync(s => s.Id == id, ct);
        if (specialization is null)
            return SpecializationErrors.NotFound(id);

        specialization.Update(name: request.Name);
        
        await dbContext.SaveChangesAsync(ct);
        return specialization.ToResponse();
    }
}
