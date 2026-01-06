namespace Studim.Api.Features.Student.Address.GetAll;

public static class GetAllAddressesMapper
{
    public static GetStudentAddressResponse ToResponse(this Domain.Address address)
        => new(
            address.Id,
            address.Type,
            address.Street,
            address.City,
            address.State,
            address.ZipCode,
            address.Country);
}
