namespace Studim.Api.Features.Address.Me.GetAll;

public static class GetAllMeMapper
{
    public static GetAllMeAddressResponse ToResponse(this Domain.Address address)
        => new(
            address.Id,
            address.Type,
            address.Street,
            address.City,
            address.State,
            address.ZipCode,
            address.Country);
}
