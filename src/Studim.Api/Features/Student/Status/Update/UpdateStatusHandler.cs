using FluentValidation;
using Microsoft.EntityFrameworkCore;
using Studim.Api.Common.Result;
using Studim.Api.Domain;
using Studim.Api.Infrastructure;

namespace Studim.Api.Features.Student.Status.Update;

public interface IUpdateStatusHandler
{
    /// <summary>
    /// Updates the status of a student.
    /// </summary>
    Task<Result<StudentStatusUpdateResponse>> HandleAsync(
        long studentId, 
        StudentStatusUpdateRequest request, 
        CancellationToken ct);
}

public sealed class UpdateStatusHandler(
    IValidator<StudentStatusUpdateRequest> validator, AppDbContext dbContext) : IUpdateStatusHandler
{
    public async Task<Result<StudentStatusUpdateResponse>> HandleAsync(
        long studentId, StudentStatusUpdateRequest request, CancellationToken ct)
    {
        var validationResult = await validator.ValidateAsync(request, ct);
        if (!validationResult.IsValid)
            return validationResult.ToError();

        var student = await dbContext.Students
            .FirstOrDefaultAsync(s => s.Id == studentId, ct);
        if (student is null)
            return StudentErrors.NotFound();

        var previousStatus = student.Status;
        if (!student.ChangeStatus(request.Status))
            return StudentErrors.InvalidStatusTransition(studentId, previousStatus, request.Status);
        
        await dbContext.SaveChangesAsync(ct);

        var allowedNextStatuses = student.GetAllowedNextStatuses();
        return student.ToStatusUpdateResponse(previousStatus, allowedNextStatuses);
    }
}
