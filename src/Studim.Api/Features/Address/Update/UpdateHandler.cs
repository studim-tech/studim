using FluentValidation;
using Microsoft.EntityFrameworkCore;
using Studim.Api.Common.Result;
using Studim.Api.Infrastructure;

namespace Studim.Api.Features.Address.Update;

public interface IUpdateAddressHandler
{
    /// <summary>
    /// Handles the update of an address.
    /// </summary>
    Task<Result<AddressResponse>> HandleAsync(
        long id,
        AddressUpdateRequest request,
        CancellationToken ct);
}

public class UpdateAddressHandler(
    IValidator<AddressUpdateRequest> validator,
    AppDbContext dbContext) : IUpdateAddressHandler
{
    public async Task<Result<AddressResponse>> HandleAsync(
        long id, AddressUpdateRequest request, CancellationToken ct)
    {
        var validationResult = await validator.ValidateAsync(request, ct);
        if (!validationResult.IsValid)
            return validationResult.ToError();

        var address = await dbContext.Addresses
            .FirstOrDefaultAsync(a => a.Id == id, ct);
        if (address is null)
            return AddressErrors.NotFound(id);

        address.Update(
            type: address.Type,
            street: request.Street,
            city: request.City,
            state: request.State,
            zipCode: request.ZipCode,
            country: request.Country
        );
        
        await dbContext.SaveChangesAsync(ct);
        return address.ToResponse();
    }
}