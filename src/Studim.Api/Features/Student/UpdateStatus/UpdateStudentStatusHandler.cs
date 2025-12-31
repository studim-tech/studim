using FluentValidation;
using Microsoft.EntityFrameworkCore;
using Studim.Api.Common.Result;
using Studim.Api.Domain;
using Studim.Api.Infrastructure;

namespace Studim.Api.Features.Student.UpdateStatus;

public record UpdateStatusRequest(
    StudentStatus Status, 
    string? Comment = null);

public record UpdateStatusResponse(
    long StudentId,
    StudentStatus PreviousStatus,
    StudentStatus CurrentStatus,
    IReadOnlyList<StudentStatus> AllowedNextStatuses);

public interface IUpdateStatusHandler
{
    /// <summary>
    /// Updates the status of a student.
    /// </summary>
    /// <param name="studentId"></param>
    /// <param name="request"></param>
    /// <param name="ct"></param>
    /// <returns></returns>
    Task<Result<UpdateStatusResponse>> HandleAsync(
        long studentId, 
        UpdateStatusRequest request, 
        CancellationToken ct);
}

public class UpdateStudentStatusHandler(
    IValidator<UpdateStatusRequest> validator,
    AppDbContext dbContext) : IUpdateStatusHandler
{
    public async Task<Result<UpdateStatusResponse>> HandleAsync(
        long studentId, 
        UpdateStatusRequest request, 
        CancellationToken ct)
    {
        var validationResult = await validator.ValidateAsync(request, ct);
        if (!validationResult.IsValid)
            return validationResult.ToError();

        var student = await dbContext.Students.FirstOrDefaultAsync(s => s.Id == studentId, ct);
        if (student is null)
            return StudentErrors.NotFound(studentId);

        var previousStatus = student.Status;
        
        var isSuccess = student.ChangeStatus(request.Status);
        if (!isSuccess)
            return StudentErrors.InvalidStatusTransition(studentId, previousStatus, request.Status);
        
        var domain = request.ToDomain(studentId, previousStatus);

        dbContext.StudentStatusHistory.Add(domain);
        await dbContext.SaveChangesAsync(ct);

        var allowedNextStatuses = student.GetAllowedNextStatuses();
        return student.ToResponse(previousStatus, allowedNextStatuses);
    }
}
