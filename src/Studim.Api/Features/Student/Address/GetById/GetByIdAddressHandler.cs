using Microsoft.EntityFrameworkCore;
using Studim.Api.Common.Result;
using Studim.Api.Features.Address;
using Studim.Api.Infrastructure;

namespace Studim.Api.Features.Student.Address.GetById;

public interface IGetByIdHandler
{
    /// <summary>
    /// Gets an address by its ID.
    /// </summary>
    /// <param name="id"></param>
    /// <param name="studentId"></param>
    /// <param name="ct"></param>
    /// <returns></returns>
    Task<Result<AddressResponse>> HandleAsync(long id, long studentId, CancellationToken ct);
}

public class GetByIdAddressHandler(AppDbContext dbContext) : IGetByIdHandler
{
    public async Task<Result<AddressResponse>> HandleAsync(long id, long studentId, CancellationToken ct)
    {
        var address = await dbContext.Addresses
            .AsNoTracking()
            .FirstOrDefaultAsync(a => a.Id == id && a.StudentId == studentId, ct);
        if (address is null)
            return AddressErrors.NotFound(id);

        return address.ToResponse();
    }
}