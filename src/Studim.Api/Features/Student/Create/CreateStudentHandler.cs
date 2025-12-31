using FluentValidation;
using Studim.Api.Infrastructure;

namespace Studim.Api.Features.Student.Create;

public record CreateStudentRequest(
    string FirstName, string LastName);

public record CreateStudentResponse(
    long Id, string FirstName, string LastName);

public interface ICreateStudentHandler
{
    /// <summary>
    /// Creates a new student based on the provided DTO.
    /// </summary>
    /// <param name="request"></param>
    /// <param name="cancellationToken"></param>
    /// <returns></returns>
    Task<CreateStudentResponse?> Handle(
        CreateStudentRequest request,
        CancellationToken cancellationToken);
}

public class CreateStudentHandler(
    IValidator<CreateStudentRequest> validator, 
    AppDbContext dbContext) : ICreateStudentHandler
{
    public async Task<CreateStudentResponse?> Handle(CreateStudentRequest request, CancellationToken cancellationToken)
    {
        var validationResult = await validator.ValidateAsync(request, cancellationToken);
        if (!validationResult.IsValid)
            return null;
        
        var domainStudent = request.ToDomain();

        dbContext.Students.Add(domainStudent);
        await dbContext.SaveChangesAsync(cancellationToken);

        return domainStudent.ToResponse();
    }
}