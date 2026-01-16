using System.Security.Claims;
using Microsoft.EntityFrameworkCore;
using Studim.Api.Common.Extensions;
using Studim.Api.Common.Result;
using Studim.Api.Features.Auth;
using Studim.Api.Features.Student;
using Studim.Api.Infrastructure;

namespace Studim.Api.Features.Contact.Me.GetAll;

public interface IGetAllMeContactsHandler
{
    /// <summary>
    /// Gets all contacts for the authenticated student.
    /// </summary>
    Task<Result<IEnumerable<ContactListItem>>> HandleAsync(
        ClaimsPrincipal user,
        CancellationToken ct);
}

public class GetAllMeContactsHandler(AppDbContext dbContext) : IGetAllMeContactsHandler
{
    public async Task<Result<IEnumerable<ContactListItem>>> HandleAsync(
        ClaimsPrincipal user,
        CancellationToken ct)
    {
        var userId = user.TryGetUserId();
        if (!userId.HasValue)
            return AuthErrors.UserNotAuthorized();

        var student = await dbContext.Students
            .FirstOrDefaultAsync(s => s.UserId == userId.Value, ct);
        if (student is null)
            return StudentErrors.NotFound();

        var contacts = await dbContext.Contacts
            .Where(c => c.StudentId == student.Id)
            .Select(c => c.ToListItem())
            .ToListAsync(ct);

        return contacts;
    }
}
