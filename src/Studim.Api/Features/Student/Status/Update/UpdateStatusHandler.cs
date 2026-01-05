using FluentValidation;
using Microsoft.EntityFrameworkCore;
using Studim.Api.Common.Result;
using Studim.Api.Domain;
using Studim.Api.Infrastructure;

namespace Studim.Api.Features.Student.Status.Update;

public record UpdateRequest(
    StudentStatus Status, 
    string? Comment = null);

public record UpdateResponse(
    long StudentId,
    StudentStatus PreviousStatus,
    StudentStatus CurrentStatus,
    IReadOnlyList<StudentStatus> AllowedNextStatuses);

public interface IUpdateStatusHandler
{
    /// <summary>
    /// Updates the status of a student.
    /// </summary>
    Task<Result<UpdateResponse>> HandleAsync(
        long studentId, 
        UpdateRequest request, 
        CancellationToken ct);
}

public sealed class UpdateStatusHandler(
    IValidator<UpdateRequest> validator, AppDbContext dbContext) : IUpdateStatusHandler
{
    public async Task<Result<UpdateResponse>> HandleAsync(
        long studentId, UpdateRequest request, CancellationToken ct)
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
        return student.ToResponse(previousStatus, allowedNextStatuses);
    }
}
