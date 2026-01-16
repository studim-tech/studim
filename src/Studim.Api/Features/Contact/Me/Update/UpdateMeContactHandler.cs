using System.Security.Claims;
using FluentValidation;
using Microsoft.EntityFrameworkCore;
using Studim.Api.Common.Extensions;
using Studim.Api.Common.Result;
using Studim.Api.Features.Auth;
using Studim.Api.Features.Student;
using Studim.Api.Infrastructure;

namespace Studim.Api.Features.Contact.Me.Update;

public interface IUpdateMeContactHandler
{
    /// <summary>
    /// Handles the update of an existing contact for the authenticated student.
    /// </summary>
    Task<Result<ContactResponse>> HandleAsync(
        ClaimsPrincipal user,
        long contactId,
        ContactUpdateRequest request,
        CancellationToken ct);
}

public class UpdateMeContactHandler(
    IValidator<ContactUpdateRequest> validator,
    AppDbContext dbContext) : IUpdateMeContactHandler
{
    public async Task<Result<ContactResponse>> HandleAsync(
        ClaimsPrincipal user,
        long contactId,
        ContactUpdateRequest request,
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

        var contact = await dbContext.Contacts
            .FirstOrDefaultAsync(c => c.Id == contactId && c.StudentId == student.Id, ct);

        if (contact is null)
            return ContactErrors.NotFound(contactId);

        contact.Update(
            name: request.Name,
            phoneNumber: request.PhoneNumber,
            email: request.Email,
            description: request.Description);

        await dbContext.SaveChangesAsync(ct);

        return contact.ToResponse();
    }
}
