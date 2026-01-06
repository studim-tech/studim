using System.Security.Claims;
using Microsoft.EntityFrameworkCore;
using Studim.Api.Common.Extensions;
using Studim.Api.Common.Result;
using Studim.Api.Domain;
using Studim.Api.Infrastructure;

namespace Studim.Api.Features.Address.Me.GetAll;

public record GetAllMeAddressResponse(
    long Id,
    AddressType Type,
    string Street,
    string City,
    string State,
    string ZipCode,
    string Country);

public interface IGetAllMeAddressesHandler
{
    /// <summary>
    /// Gets all addresses for the currently authenticated student.
    /// </summary>
    Task<Result<IEnumerable<GetAllMeAddressResponse>>> HandleAsync(
        ClaimsPrincipal claims,
        CancellationToken ct);
}

public class GetAllMeAddressesHandler(AppDbContext dbContext) : IGetAllMeAddressesHandler
{
    public async Task<Result<IEnumerable<GetAllMeAddressResponse>>> HandleAsync(
        ClaimsPrincipal claims,
        CancellationToken ct)
    {
        var userId = claims.TryGetUserId();
        if (userId is null)
            return AuthErrors.UserNotFound();

        var student = await dbContext.Students
            .FirstOrDefaultAsync(s => s.UserId == userId, ct);
        if (student is null)
            return StudentErrors.NotFound();

        var addresses = await dbContext.Addresses
            .Where(a => a.StudentId == student.Id)
            .Select(a => a.ToResponse())
            .ToListAsync(ct);

        return addresses;
    }
}
