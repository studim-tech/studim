using System.Security.Claims;
using FluentValidation;
using Studim.Api.Common.Extensions;
using Studim.Api.Common.Result;
using Studim.Api.Infrastructure;

namespace Studim.Api.Features.Student.Me.Create;

public record CreateRequest(
    string FirstName, 
    string LastName);

public record CreateResponse(
    long Id, 
    string FirstName, 
    string LastName);

public interface ICreateMeHandler
{
    /// <summary>
    /// Creates a new student profile for the current user.
    /// </summary>
    Task<Result<CreateResponse>> HandleAsync(
        ClaimsPrincipal claims,
        CreateRequest request,
        CancellationToken ct);
}

public class CreateMeHandler(
    IValidator<CreateRequest> validator, 
    AppDbContext dbContext) : ICreateMeHandler
{
    public async Task<Result<CreateResponse>> HandleAsync(
        ClaimsPrincipal claims,
        CreateRequest request, 
        CancellationToken ct = default)
    {
        var userId = claims.TryGetUserId();
        if (userId is null)
            return AuthErrors.UserNotFound();
        
        var validationResult = await validator.ValidateAsync(request, ct);
        if (!validationResult.IsValid)
            return validationResult.ToError();
        
        var student = request.ToDomain(userId.Value);
        dbContext.Students.Add(student);
        
        await dbContext.SaveChangesAsync(ct);
        return student.ToResponse();
    }
}
