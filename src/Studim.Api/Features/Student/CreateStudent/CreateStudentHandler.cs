using System.Security.Claims;
using FluentValidation;
using Studim.Api.Common.Extensions;
using Studim.Api.Common.Result;
using Studim.Api.Infrastructure;

namespace Studim.Api.Features.Student.CreateStudent;

public record CreateStudentRequest(
    string FirstName, 
    string LastName);

public record CreateStudentResponse(
    long Id, 
    string FirstName, 
    string LastName);

public interface ICreateStudentHandler
{
    /// <summary>
    /// Creates a new student from invitation token.
    /// </summary>
    Task<Result<CreateStudentResponse>> HandleAsync(
        ClaimsPrincipal claims,
        CreateStudentRequest request,
        CancellationToken ct);
}

public class CreateStudentHandler(
    IValidator<CreateStudentRequest> validator, 
    AppDbContext dbContext) : ICreateStudentHandler
{
    public async Task<Result<CreateStudentResponse>> HandleAsync(
        ClaimsPrincipal claims,
        CreateStudentRequest request, 
        CancellationToken ct = default)
    {
        var validationResult = await validator.ValidateAsync(request, ct);
        if (!validationResult.IsValid)
            return validationResult.ToError();
        
        var userId = claims.TryGetUserId();
        if (userId is null)
            return AuthErrors.UserNotFound();
        
        var student = request.ToDomain(userId.Value);
        dbContext.Students.Add(student);
        
        await dbContext.SaveChangesAsync(ct);
        return student.ToCreateStudentResponse();
    }
}