using FluentValidation;
using Microsoft.EntityFrameworkCore;
using Studim.Api.Common.Result;
using Studim.Api.Features.University;
using Studim.Api.Infrastructure;

namespace Studim.Api.Features.Enrollment.Update;

public interface IUpdateHandler
{
    /// <summary>
    /// Handles the update of an enrollment.
    /// </summary>
    Task<Result<EnrollmentResponse>> HandleAsync(
        long id,
        EnrollmentUpdateRequest request,
        CancellationToken ct);
}

public class UpdateHandler(
    IValidator<EnrollmentUpdateRequest> validator,
    AppDbContext dbContext) : IUpdateHandler
{
    public async Task<Result<EnrollmentResponse>> HandleAsync(
        long id, EnrollmentUpdateRequest request, CancellationToken ct)
    {
        var validationResult = await validator.ValidateAsync(request, ct);
        if (!validationResult.IsValid)
            return validationResult.ToError();

        var enrollment = await dbContext.Enrollments
            .FirstOrDefaultAsync(e => e.Id == id, ct);
        if (enrollment is null)
            return EnrollmentErrors.NotFound(id);

        if (request.SpecializationId.HasValue)
        {
            var specialization = await dbContext.Specializations
                .AsNoTracking()
                .FirstOrDefaultAsync(u => u.Id == request.SpecializationId, ct);
            if (specialization is null)
                return SpecializationErrors.NotFound(request.SpecializationId.Value);
        }

        enrollment.Update(
            specializationId: request.SpecializationId);
        
        await dbContext.SaveChangesAsync(ct);
        return enrollment.ToResponse();
    }
}
