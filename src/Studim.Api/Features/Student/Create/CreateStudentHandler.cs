using FluentValidation;
using Microsoft.EntityFrameworkCore;
using Studim.Api.Common;
using Studim.Api.Common.Result;
using Studim.Api.Infrastructure;

namespace Studim.Api.Features.Student.Create;

public record CreateStudentRequest(
    string Email, string FirstName, string LastName);

public record CreateStudentResponse(
    long Id, string Email, string FirstName, string LastName);

public interface ICreateStudentHandler
{
    /// <summary>
    /// Creates a new student from invitation token.
    /// </summary>
    Task<Result<CreateStudentResponse>> HandleAsync(
        string invitationToken,
        CreateStudentRequest request,
        CancellationToken ct = default);
}

public class CreateStudentHandler(
    IValidator<CreateStudentRequest> validator, 
    AppDbContext dbContext) : ICreateStudentHandler
{
    public async Task<Result<CreateStudentResponse>> HandleAsync(
        string invitationToken,
        CreateStudentRequest request, 
        CancellationToken ct = default)
    {
        var validationResult = await validator.ValidateAsync(request, ct);
        if (!validationResult.IsValid)
            return validationResult.ToError();
        
        var invitation = await dbContext.Invitations
            .FirstOrDefaultAsync(i => i.Token == invitationToken, ct);
        
        if (invitation is null)
            return InvitationErrors.TokenNotFound();
        
        if (invitation.IsCompleted)
            return InvitationErrors.TokenAlreadyUsed();
        
        if (invitation.ExpiresAt < DateTime.UtcNow)
            return InvitationErrors.TokenExpired();
        
        var student = request.ToDomain(invitation.Id);

        invitation.Complete();
        dbContext.Students.Add(student);
        
        await dbContext.SaveChangesAsync(ct);
        return student.ToResponse();
    }
}