using Microsoft.EntityFrameworkCore;
using Studim.Api.Common.Result;
using Studim.Api.Features.Address;
using Studim.Api.Infrastructure;

namespace Studim.Api.Features.Student.Address.GetById;

public interface IGetByIdAddressHandler
{
    /// <summary>
    /// Gets an address by its ID.
    /// </summary>
    /// <param name="studentId"></param>
    /// <param name="addressId"></param>
    /// <param name="ct"></param>
    /// <returns></returns>
    Task<Result<AddressResponse>> HandleAsync(
        long studentId, 
        long addressId, 
        CancellationToken ct);
}

public class GetByIdAddressHandler(AppDbContext dbContext) : IGetByIdAddressHandler
{
    public async Task<Result<AddressResponse>> HandleAsync(
        long studentId,
        long addressId, 
        CancellationToken ct)
    {
        var address = await dbContext.Addresses
            .AsNoTracking()
            .FirstOrDefaultAsync(a => a.Id == addressId && 
                                      a.StudentId == studentId &&
                                      a.Type != Domain.AddressType.University, ct);
        if (address is null)
            return AddressErrors.NotFound(addressId);

        return address.ToResponse();
    }
}