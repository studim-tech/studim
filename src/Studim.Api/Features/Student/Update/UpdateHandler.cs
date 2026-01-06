using FluentValidation;
using Microsoft.EntityFrameworkCore;
using Studim.Api.Common.Result;
using Studim.Api.Infrastructure;

namespace Studim.Api.Features.Student.Update;

public record UpdateStudentRequest(
    string? FirstName, 
    string? LastName);

public record UpdateStudentResponse(
    long Id, 
    string FirstName, 
    string LastName);

public interface IUpdateHandler
{
    /// <summary>
    /// Handles the update of a student's information.
    /// </summary>
    /// <param name="id"></param>
    /// <param name="request"></param>
    /// <param name="ct"></param>
    /// <returns></returns>
    Task<Result<UpdateStudentResponse>> HandleAsync(
        long id,
        UpdateStudentRequest request,
        CancellationToken ct);
}

public class UpdateHandler(
    IValidator<UpdateStudentRequest> validator,
    AppDbContext dbContext) : IUpdateHandler
{
    public async Task<Result<UpdateStudentResponse>> HandleAsync(
        long id, UpdateStudentRequest request, CancellationToken ct)
    {
        var validationResult = await validator.ValidateAsync(request, ct);
        if (!validationResult.IsValid)
            return validationResult.ToError();

        var student = await dbContext.Students
            .FirstOrDefaultAsync(s => s.Id == id, ct);
        if (student is null)
            return StudentErrors.NotFound();

        student.Update(
            firstName: request.FirstName, 
            lastName: request.LastName
        );
        await dbContext.SaveChangesAsync(ct);
        return student.ToUpdateStudentResponse();
    }
}
