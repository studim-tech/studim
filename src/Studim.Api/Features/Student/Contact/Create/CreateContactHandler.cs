using FluentValidation;
using Studim.Api.Common.Result;
using Studim.Api.Infrastructure;
using Studim.Api.Features.Contact;

namespace Studim.Api.Features.Student.Contact.Create;

public interface ICreateContactHandler
{
    /// <summary>
    /// Handles the creation of a new contact for a student.
    /// </summary>
    Task<Result<ContactResponse>> HandleAsync(
        long studentId,
        ContactCreateRequest request,
        CancellationToken ct);
}

public class CreateContactHandler(
    IValidator<ContactCreateRequest> validator,
    AppDbContext dbContext) : ICreateContactHandler
{
    public async Task<Result<ContactResponse>> HandleAsync(
        long studentId, 
        ContactCreateRequest request, 
        CancellationToken ct)
    {
        var validationResult = await validator.ValidateAsync(request, ct);
        if (!validationResult.IsValid)
            return validationResult.ToError();

        var student = await dbContext.Students
            .FindAsync([studentId], ct);
        if (student is null)
            return StudentErrors.NotFound();
        
        var contact = request.ToDomain(studentId: studentId);
        
        dbContext.Contacts.Add(contact);
        await dbContext.SaveChangesAsync(ct);

        return contact.ToResponse();
    }
}
