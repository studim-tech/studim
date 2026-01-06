using System.Security.Claims;
using FluentValidation;
using Microsoft.EntityFrameworkCore;
using Studim.Api.Common.Extensions;
using Studim.Api.Common.Result;
using Studim.Api.Infrastructure;

namespace Studim.Api.Features.Student.Me.Update;

public record UpdateMeStudentRequest(
    string? FirstName,
    string? LastName);

public record UpdateMeStudentResponse(
    long Id,
    string FirstName,
    string LastName);

public interface IUpdateMeHandler
{
    /// <summary>
    /// Handles updating the current student's information
    /// </summary>
    /// <param name="claims"></param>
    /// <param name="request"></param>
    /// <param name="ct"></param>
    /// <returns></returns>
    Task<Result<UpdateMeStudentResponse>> HandleAsync(
        ClaimsPrincipal claims,
        UpdateMeStudentRequest request, 
        CancellationToken ct);
}
public class UpdateMeHandler(
    IValidator<UpdateMeStudentRequest> validator,
    AppDbContext dbContext
) : IUpdateMeHandler
{
    public async Task<Result<UpdateMeStudentResponse>> HandleAsync(
        ClaimsPrincipal claims, 
        UpdateMeStudentRequest request, 
        CancellationToken ct)
    {
        var userId = claims.TryGetUserId();
        if (userId is null)
            return AuthErrors.UserNotFound();
        
        var validationResult = await validator.ValidateAsync(request, ct);
        if (!validationResult.IsValid)
            return validationResult.ToError();

        var student = await dbContext.Students
            .FirstOrDefaultAsync(s => s.UserId == userId, ct);
        if (student is null)
            return StudentErrors.NotFound();

        student.Update( 
            firstName: request.FirstName ?? student.FirstName,
            lastName: request.LastName ?? student.LastName 
        );

        dbContext.Students.Update(student);
        await dbContext.SaveChangesAsync(ct);
        
        return student.ToResponse();
    }
}