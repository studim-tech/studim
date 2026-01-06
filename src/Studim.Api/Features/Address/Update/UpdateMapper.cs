namespace Studim.Api.Features.Address.Update;

public static class UpdateMapper
{
    public static UpdateAddressResponse ToUpdateResponse(this Domain.Address address)
        => new(
            address.Id,
            address.Type,
            address.Street,
            address.City,
            address.State,
            address.ZipCode,
            address.Country);
}