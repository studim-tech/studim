namespace Studim.Api.Features.Student.Address.Create;

public static class CreateAddressMapper
{
    public static CreateStudentAddressResponse ToResponse(
        this Domain.Address address) => new CreateStudentAddressResponse(
        address.Id,
        address.Type,
        address.Street,
        address.City,
        address.State,
        address.ZipCode,
        address.Country);
    
    public static Domain.Address ToDomain(
        this CreateStudentAddressRequest request, 
        long studentId) => Domain.Address.CreateForStudent(
        request.Type,
        studentId,
        request.Street,
        request.City,
        request.State,
        request.ZipCode,
        request.Country);
}