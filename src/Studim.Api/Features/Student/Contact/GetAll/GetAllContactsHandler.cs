using Microsoft.EntityFrameworkCore;
using Studim.Api.Common.Result;
using Studim.Api.Features.Contact;
using Studim.Api.Infrastructure;

namespace Studim.Api.Features.Student.Contact.GetAll;

public interface IGetAllContactsHandler
{
    /// <summary>
    /// Gets all contacts for a specific student.
    /// </summary>
    Task<Result<IEnumerable<ContactListItem>>> HandleAsync(
        long studentId,
        CancellationToken ct);
}

public class GetAllContactsHandler(AppDbContext dbContext) : IGetAllContactsHandler
{
    public async Task<Result<IEnumerable<ContactListItem>>> HandleAsync(
        long studentId,
        CancellationToken ct)
    {
        var studentExists = await dbContext.Students
            .AnyAsync(s => s.Id == studentId, ct);
        if (!studentExists)
            return StudentErrors.NotFound();

        var contacts = await dbContext.Contacts
            .Where(c => c.StudentId == studentId)
            .Select(c => c.ToListItem())
            .ToListAsync(ct);

        return contacts;
    }
}
