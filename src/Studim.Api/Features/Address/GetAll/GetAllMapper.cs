namespace Studim.Api.Features.Address.GetAll;

public static class GetAllMapper
{
    public static AddressDto ToResponse(
        this Domain.Address address) => new(
            address.Id,
            address.Type,
            address.Street,
            address.City,
            address.State,
            address.ZipCode,
            address.Country);
}