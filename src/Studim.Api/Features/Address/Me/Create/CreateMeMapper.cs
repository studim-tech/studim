namespace Studim.Api.Features.Address.Me.Create;

public static class CreateMeMapper
{
    public static Domain.Address ToDomain(this CreateMeAddressRequest request, long studentId)
        => Domain.Address.CreateForStudent(
            type: request.Type,
            studentId: studentId,
            street: request.Street,
            city: request.City,
            state: request.State,
            zipCode: request.ZipCode,
            country: request.Country);

    public static CreateMeAddressResponse ToResponse(this Domain.Address address)
        => new(
            address.Id,
            address.Type,
            address.Street,
            address.City,
            address.State,
            address.ZipCode,
            address.Country);
}
