using System.Security.Claims;
using Microsoft.EntityFrameworkCore;
using Studim.Api.Common.Extensions;
using Studim.Api.Common.Result;
using Studim.Api.Features.Auth;
using Studim.Api.Features.Student;
using Studim.Api.Infrastructure;

namespace Studim.Api.Features.Address.Me.GetAll;

public interface IGetAllMeAddressesHandler
{
    /// <summary>
    /// Gets all addresses for the currently authenticated student.
    /// </summary>
    Task<Result<IEnumerable<AddressListItem>>> HandleAsync(
        ClaimsPrincipal claims,
        CancellationToken ct);
}

public class GetAllMeAddressesHandler(AppDbContext dbContext) : IGetAllMeAddressesHandler
{
    public async Task<Result<IEnumerable<AddressListItem>>> HandleAsync(
        ClaimsPrincipal claims,
        CancellationToken ct)
    {
        var userId = claims.TryGetUserId();
        if (userId is null)
            return AuthErrors.UserNotAuthorized();

        var student = await dbContext.Students
            .FirstOrDefaultAsync(s => s.UserId == userId, ct);
        if (student is null)
            return StudentErrors.NotFound();

        var addresses = await dbContext.Addresses
            .Where(a => a.StudentId == student.Id)
            .Select(a => a.ToListItem())
            .ToListAsync(ct);

        return addresses;
    }
}
