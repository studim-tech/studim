using System.Security.Claims;
using FluentValidation;
using Microsoft.EntityFrameworkCore;
using Studim.Api.Common.Extensions;
using Studim.Api.Common.Result;
using Studim.Api.Features.Auth;
using Studim.Api.Features.Student;
using Studim.Api.Infrastructure;

namespace Studim.Api.Features.Contact.Me.Create;

public interface ICreateMeContactHandler
{
    /// <summary>
    /// Handles the creation of a new contact for the authenticated student.
    /// </summary>
    Task<Result<ContactResponse>> HandleAsync(
        ClaimsPrincipal user,
        ContactCreateRequest request,
        CancellationToken ct);
}

public class CreateMeContactHandler(
    IValidator<ContactCreateRequest> validator,
    AppDbContext dbContext) : ICreateMeContactHandler
{
    public async Task<Result<ContactResponse>> HandleAsync(
        ClaimsPrincipal user,
        ContactCreateRequest request,
        CancellationToken ct)
    {
        var validationResult = await validator.ValidateAsync(request, ct);
        if (!validationResult.IsValid)
            return validationResult.ToError();

        var userId = user.TryGetUserId();
        if (!userId.HasValue)
            return AuthErrors.UserNotAuthorized();

        var student = await dbContext.Students
            .FirstOrDefaultAsync(s => s.UserId == userId.Value, ct);
        if (student is null)
            return StudentErrors.NotFound();

        var contact = request.ToDomain(studentId: student.Id);
        
        dbContext.Contacts.Add(contact);
        await dbContext.SaveChangesAsync(ct);

        return contact.ToResponse();
    }
}
