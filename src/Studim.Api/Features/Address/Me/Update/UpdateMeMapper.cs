namespace Studim.Api.Features.Address.Me.Update;

public static class UpdateMeMapper
{
    public static UpdateMeAddressResponse ToResponse(this Domain.Address address)
        => new(
            address.Id,
            address.Street,
            address.City,
            address.State,
            address.ZipCode,
            address.Country);
}
