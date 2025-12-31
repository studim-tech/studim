using FluentValidation;
using Studim.Api.Infrastructure;
using Microsoft.EntityFrameworkCore;

namespace Studim.Api.Features.Student.Update;

public record UpdateStudentRequest(
    string FirstName, string LastName);

public record UpdateStudentResponse(
    long Id, string FirstName, string LastName);

public interface IUpdateStudentHandler
{
    Task<UpdateStudentResponse?> Handle(
        long id,
        UpdateStudentRequest request,
        CancellationToken cancellationToken);
}

public class UpdateStudentHandler(
    IValidator<UpdateStudentRequest> validator,
    AppDbContext dbContext) : IUpdateStudentHandler
{
    public async Task<UpdateStudentResponse?> Handle(
        long id,
        UpdateStudentRequest request,
        CancellationToken cancellationToken)
    {
        var validationResult = await validator.ValidateAsync(request, cancellationToken);
        if (!validationResult.IsValid)
            return null;

        var student = await dbContext.Students
            .FirstOrDefaultAsync(s => s.Id == id, cancellationToken);

        if (student is null)
            return null;

        var updatedStudent = request.ToDomain(id);

        dbContext.Entry(student).CurrentValues.SetValues(updatedStudent);
        await dbContext.SaveChangesAsync(cancellationToken);

        return updatedStudent.ToUpdateResponse();
    }
}
