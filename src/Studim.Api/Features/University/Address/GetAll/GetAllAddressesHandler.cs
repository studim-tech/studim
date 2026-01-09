using Microsoft.EntityFrameworkCore;
using Studim.Api.Common.Result;
using Studim.Api.Domain;
using Studim.Api.Features.Address;
using Studim.Api.Infrastructure;

namespace Studim.Api.Features.University.Address.GetAll;

public interface IGetAllUniversityAddressesHandler
{
    /// <summary>
    /// Gets all addresses for a specific university.
    /// </summary>
    Task<Result<IEnumerable<AddressResponse>>> HandleAsync(
        long universityId,
        CancellationToken ct);
}

public class GetAllAddressesHandler(AppDbContext dbContext) : IGetAllUniversityAddressesHandler
{
    public async Task<Result<IEnumerable<AddressResponse>>> HandleAsync(
        long universityId,
        CancellationToken ct)
    {
        var universityExists = await dbContext.Universities
            .AnyAsync(u => u.Id == universityId, ct);
        if (!universityExists)
            return UniversityErrors.NotFound(universityId);

        var addresses = await dbContext.Addresses
            .Where(a => a.UniversityId == universityId)
            .Select(a => a.ToResponse())
            .ToListAsync(ct);

        return addresses;
    }
}
