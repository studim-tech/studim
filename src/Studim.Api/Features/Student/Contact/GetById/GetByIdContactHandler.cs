using Microsoft.EntityFrameworkCore;
using Studim.Api.Common.Result;
using Studim.Api.Features.Contact;
using Studim.Api.Infrastructure;

namespace Studim.Api.Features.Student.Contact.GetById;

public interface IGetByIdContactHandler
{
    /// <summary>
    /// Gets a specific contact by ID for a student.
    /// </summary>
    Task<Result<ContactDetailResponse>> HandleAsync(
        long studentId,
        long contactId,
        CancellationToken ct);
}

public class GetByIdContactHandler(AppDbContext dbContext) : IGetByIdContactHandler
{
    public async Task<Result<ContactDetailResponse>> HandleAsync(
        long studentId,
        long contactId,
        CancellationToken ct)
    {
        var studentExists = await dbContext.Students
            .AnyAsync(s => s.Id == studentId, ct);
        if (!studentExists)
            return StudentErrors.NotFound();

        var contact = await dbContext.Contacts
            .FirstOrDefaultAsync(c => c.Id == contactId && 
                                      c.StudentId == studentId, ct);
        if (contact is null)
            return ContactErrors.NotFound(contactId);

        return contact.ToDetailResponse();
    }
}
