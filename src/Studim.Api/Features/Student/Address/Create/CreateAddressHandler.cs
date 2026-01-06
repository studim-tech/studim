using FluentValidation;
using Studim.Api.Common.Result;
using Studim.Api.Domain;
using Studim.Api.Infrastructure;

namespace Studim.Api.Features.Student.Address.Create;

public record CreateStudentAddressRequest(
    AddressType Type,
    string Street,
    string City,
    string State,
    string ZipCode,
    string Country
);

public record CreateStudentAddressResponse(
    long Id,
    AddressType Type,
    string Street,
    string City,
    string State,
    string ZipCode,
    string Country
);

public interface ICreateAddressHandler
{
    /// <summary>
    /// Handles the creation of a new address for a student.
    /// </summary>
    /// <param name="studentId"></param>
    /// <param name="request"></param>
    /// <param name="ct"></param>
    /// <returns></returns>
    Task<Result<CreateStudentAddressResponse>> HandleAsync(
        long studentId,
        CreateStudentAddressRequest request,
        CancellationToken ct);
}

public class CreateAddressHandler (
    IValidator<CreateStudentAddressRequest> validator,
    AppDbContext dbContext) : ICreateAddressHandler
{
    public async Task<Result<CreateStudentAddressResponse>> HandleAsync(
        long studentId, CreateStudentAddressRequest request, CancellationToken ct)
    {
        var validationResult = await validator.ValidateAsync(request, ct);
        if (!validationResult.IsValid)
            return validationResult.ToError();

        var student = await dbContext.Students
            .FindAsync([studentId], ct);
        if (student is null)
            return StudentErrors.NotFound();
        
        var address = request.ToDomain(studentId);
        
        dbContext.Addresses.Add(address);
        await dbContext.SaveChangesAsync(ct);

        return address.ToResponse();
    }
}