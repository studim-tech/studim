
namespace Studim.Api.Features.Address.GetById;

public static class GetByIdMapper
{
    public static GetByIdAddressResponse ToResponse(
        this Domain.Address address) => new(
            address.Id,
            address.Type,
            address.Street,
            address.City,
            address.State,
            address.ZipCode,
            address.Country);
}