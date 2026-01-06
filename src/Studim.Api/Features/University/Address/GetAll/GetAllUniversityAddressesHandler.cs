using Microsoft.EntityFrameworkCore;
using Studim.Api.Common.Result;
using Studim.Api.Domain;
using Studim.Api.Infrastructure;

namespace Studim.Api.Features.University.Address.GetAll;

public record GetUniversityAddressResponse(
    long Id,
    AddressType Type,
    string Street,
    string City,
    string State,
    string ZipCode,
    string Country);

public interface IGetAllUniversityAddressesHandler
{
    /// <summary>
    /// Gets all addresses for a specific university.
    /// </summary>
    Task<Result<IEnumerable<GetUniversityAddressResponse>>> HandleAsync(
        long universityId,
        CancellationToken ct);
}

public class GetAllUniversityAddressesHandler(AppDbContext dbContext) : IGetAllUniversityAddressesHandler
{
    public async Task<Result<IEnumerable<GetUniversityAddressResponse>>> HandleAsync(
        long universityId,
        CancellationToken ct)
    {
        var universityExists = await dbContext.Universities
            .AnyAsync(u => u.Id == universityId, ct);
        if (!universityExists)
            return UniversityErrors.NotFound();

        var addresses = await dbContext.Addresses
            .Where(a => a.UniversityId == universityId)
            .Select(a => a.ToResponse())
            .ToListAsync(ct);

        return addresses;
    }
}
