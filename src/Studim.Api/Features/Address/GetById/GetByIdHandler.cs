using Studim.Api.Common.Result;
using Studim.Api.Infrastructure;

namespace Studim.Api.Features.Address.GetById;

public interface IGetByIdHandler
{
    /// <summary>
    /// Gets an address by its ID.
    /// </summary>
    /// <param name="id"></param>
    /// <param name="ct"></param>
    /// <returns></returns>
    Task<Result<AddressResponse>> HandleAsync(long id, CancellationToken ct);
}

public class GetByIdHandler(AppDbContext dbContext) : IGetByIdHandler
{
    public async Task<Result<AddressResponse>> HandleAsync(long id, CancellationToken ct)
    {
        var address = await dbContext.Addresses.FindAsync([id], ct);
        if (address is null)
            return AddressErrors.NotFound(id);

        return address.ToResponse();
    }
}