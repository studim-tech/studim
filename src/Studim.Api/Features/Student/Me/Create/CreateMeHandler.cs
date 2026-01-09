using System.Security.Claims;
using FluentValidation;
using Studim.Api.Common.Extensions;
using Studim.Api.Common.Result;
using Studim.Api.Features.Auth;
using Studim.Api.Infrastructure;

namespace Studim.Api.Features.Student.Me.Create;

public interface ICreateMeHandler
{
    /// <summary>
    /// Creates a new student profile for the current user.
    /// </summary>
    Task<Result<StudentResponse>> HandleAsync(
        ClaimsPrincipal claims,
        StudentCreateRequest request,
        CancellationToken ct);
}

public class CreateMeHandler(
    IValidator<StudentCreateRequest> validator, 
    AppDbContext dbContext) : ICreateMeHandler
{
    public async Task<Result<StudentResponse>> HandleAsync(
        ClaimsPrincipal claims,
        StudentCreateRequest request, 
        CancellationToken ct = default)
    {
        var userId = claims.TryGetUserId();
        if (userId is null)
            return AuthErrors.UserNotAuthorized();
        
        var validationResult = await validator.ValidateAsync(request, ct);
        if (!validationResult.IsValid)
            return validationResult.ToError();
        
        var student = request.ToDomain(userId.Value);
        dbContext.Students.Add(student);
        
        await dbContext.SaveChangesAsync(ct);
        return student.ToResponse();
    }
}
