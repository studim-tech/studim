using FluentValidation;
using Microsoft.EntityFrameworkCore;
using Studim.Api.Common.Result;
using Studim.Api.Domain;
using Studim.Api.Infrastructure;

namespace Studim.Api.Features.Address.Update;

public record UpdateAddressRequest(
    AddressType? Type,
    string? Street,
    string? City,
    string? State,
    string? ZipCode,
    string? Country);

public record UpdateAddressResponse(
    long Id,
    AddressType Type,
    string Street,
    string City,
    string State,
    string ZipCode,
    string Country);

public interface IUpdateAddressHandler
{
    /// <summary>
    /// Handles the update of an address.
    /// </summary>
    Task<Result<UpdateAddressResponse>> HandleAsync(
        long id,
        UpdateAddressRequest request,
        CancellationToken ct);
}

public class UpdateAddressHandler(
    IValidator<UpdateAddressRequest> validator,
    AppDbContext dbContext) : IUpdateAddressHandler
{
    public async Task<Result<UpdateAddressResponse>> HandleAsync(
        long id, UpdateAddressRequest request, CancellationToken ct)
    {
        var validationResult = await validator.ValidateAsync(request, ct);
        if (!validationResult.IsValid)
            return validationResult.ToError();

        var address = await dbContext.Addresses
            .FirstOrDefaultAsync(a => a.Id == id, ct);
        if (address is null)
            return AddressErrors.NotFound();

        address.Update(
            type: address.Type,
            street: request.Street,
            city: request.City,
            state: request.State,
            zipCode: request.ZipCode,
            country: request.Country
        );
        
        await dbContext.SaveChangesAsync(ct);
        return address.ToUpdateResponse();
    }
}