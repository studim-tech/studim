using FluentValidation;
using Studim.Api.Common;
using Studim.Api.Infrastructure;
using Microsoft.EntityFrameworkCore;
using Studim.Api.Common.Result;

namespace Studim.Api.Features.Student.Update;

public record UpdateStudentRequest(
    string FirstName, string LastName);

public record UpdateStudentResponse(
    long Id, string Email, string FirstName, string LastName);

public interface IUpdateStudentHandler
{
    /// <summary>
    /// Updates an existing student profile.
    /// </summary>
    Task<Result<UpdateStudentResponse>> HandleAsync(
        long id,
        UpdateStudentRequest request,
        CancellationToken ct = default);
}

public class UpdateStudentHandler(
    IValidator<UpdateStudentRequest> validator,
    AppDbContext dbContext) : IUpdateStudentHandler
{
    public async Task<Result<UpdateStudentResponse>> HandleAsync(
        long id,
        UpdateStudentRequest request,
        CancellationToken ct = default)
    {
        var validationResult = await validator.ValidateAsync(request, ct);
        if (!validationResult.IsValid)
            return validationResult.ToError();

        var student = await dbContext.Students
            .FirstOrDefaultAsync(s => s.Id == id, ct);

        if (student is null)
            return StudentErrors.NotFound(id);

        student.UpdateProfile(request.FirstName, request.LastName);
        await dbContext.SaveChangesAsync(ct);

        return student.ToUpdateResponse();
    }
}
