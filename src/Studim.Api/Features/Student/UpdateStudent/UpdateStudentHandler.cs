using FluentValidation;
using Microsoft.EntityFrameworkCore;
using Studim.Api.Common.Result;
using Studim.Api.Infrastructure;

namespace Studim.Api.Features.Student.UpdateStudent;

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

        student.Update(
            request.FirstName, 
            request.LastName);
        
        await dbContext.SaveChangesAsync(ct);

        return student.ToUpdateStudentResponse();
    }
}
