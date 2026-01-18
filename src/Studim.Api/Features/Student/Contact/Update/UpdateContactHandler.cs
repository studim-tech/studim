using FluentValidation;
using Microsoft.EntityFrameworkCore;
using Studim.Api.Common.Result;
using Studim.Api.Features.Contact;
using Studim.Api.Infrastructure;

namespace Studim.Api.Features.Student.Contact.Update;

public interface IUpdateContactHandler
{
    /// <summary>
    /// Handles the update of an existing contact for a student.
    /// </summary>
    Task<Result<ContactResponse>> HandleAsync(
        long studentId,
        long contactId,
        ContactUpdateRequest request,
        CancellationToken ct);
}

public class UpdateContactHandler(
    IValidator<ContactUpdateRequest> validator,
    AppDbContext dbContext) : IUpdateContactHandler
{
    public async Task<Result<ContactResponse>> HandleAsync(
        long studentId,
        long contactId,
        ContactUpdateRequest request,
        CancellationToken ct)
    {
        var validationResult = await validator.ValidateAsync(request, ct);
        if (!validationResult.IsValid)
            return validationResult.ToError();

        var studentExists = await dbContext.Students
            .AnyAsync(s => s.Id == studentId, ct);
        if (!studentExists)
            return StudentErrors.NotFound();

        var contact = await dbContext.Contacts
            .FirstOrDefaultAsync(c => c.Id == contactId && c.StudentId == studentId, ct);

        if (contact is null)
            return ContactErrors.NotFound(contactId);

        contact.Update(
            name: request.Name,
            phoneNumber: request.PhoneNumber,
            email: request.Email,
            description: request.Description
        );

        await dbContext.SaveChangesAsync(ct);

        return contact.ToResponse();
    }
}
