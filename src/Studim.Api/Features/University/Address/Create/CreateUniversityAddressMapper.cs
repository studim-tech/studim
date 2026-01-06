using Studim.Api.Domain;

namespace Studim.Api.Features.University.Address.Create;

public static class CreateUniversityAddressMapper
{
    public static CreateUniversityAddressResponse ToResponse(
        this Domain.Address address) => new(
            address.Id,
            address.Type,
            address.Street,
            address.City,
            address.State,
            address.ZipCode,
            address.Country);

    public static Domain.Address ToDomain(
        this CreateUniversityAddressRequest request,
        long universityId) => Domain.Address.CreateForUniversity(
            universityId: universityId,
            street: request.Street,
            city: request.City,
            state: request.State,
            zipCode: request.ZipCode,
            country: request.Country);
}
