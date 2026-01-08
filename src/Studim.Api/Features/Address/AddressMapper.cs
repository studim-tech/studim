using Studim.Api.Domain;

namespace Studim.Api.Features.Address;

public static class AddressMapper
{
    #region Domain Mappings

    public static Domain.Address ToDomain(this AddressCreateRequest request,
        long? studentId = null,
        long? universityId = null)
    {
        if(studentId is not null)
            return Domain.Address.CreateForStudent(
                type: request.Type,
                studentId: studentId.Value,
                street: request.Street,
                city: request.City,
                state: request.State,
                zipCode: request.ZipCode,
                country: request.Country);
        
        if(universityId is not null)
            return Domain.Address.CreateForUniversity(
                universityId: universityId.Value,
                street: request.Street,
                city: request.City,
                state: request.State,
                zipCode: request.ZipCode,
                country: request.Country);
        
        throw new ArgumentException("Either studentId or universityId must be provided.");
    }
       
    #endregion

    #region Response Mappings

    public static AddressResponse ToResponse(this Domain.Address address)
        => new(
            address.Id,
            address.Type,
            address.Street,
            address.City,
            address.State,
            address.ZipCode,
            address.Country);

    public static AddressListItem ToListItem(this Domain.Address address)
        => new(
            address.Id,
            address.Type,
            address.Street,
            address.City,
            address.State,
            address.ZipCode,
            address.Country);

    #endregion
}
