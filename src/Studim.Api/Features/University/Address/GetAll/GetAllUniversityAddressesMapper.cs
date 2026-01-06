namespace Studim.Api.Features.University.Address.GetAll;

public static class GetAllUniversityAddressesMapper
{
    public static GetUniversityAddressResponse ToResponse(this Domain.Address address)
        => new(
            address.Id,
            address.Type,
            address.Street,
            address.City,
            address.State,
            address.ZipCode,
            address.Country);
}
