using FluentValidation;
using Studim.Api.Common.Result;
using Studim.Api.Infrastructure;
using Studim.Api.Features.Address;

namespace Studim.Api.Features.Student.Address.Create;

public interface ICreateAddressHandler
{
    /// <summary>
    /// Handles the creation of a new address for a student.
    /// </summary>
    /// <param name="studentId"></param>
    /// <param name="request"></param>
    /// <param name="ct"></param>
    /// <returns></returns>
    Task<Result<AddressResponse>> HandleAsync(
        long studentId,
        AddressCreateRequest request,
        CancellationToken ct);
}

public class CreateAddressHandler (
    IValidator<AddressCreateRequest> validator,
    AppDbContext dbContext) : ICreateAddressHandler
{
    public async Task<Result<AddressResponse>> HandleAsync(
        long studentId, AddressCreateRequest request, CancellationToken ct)
    {
        var validationResult = await validator.ValidateAsync(request, ct);
        if (!validationResult.IsValid)
            return validationResult.ToError();

        var student = await dbContext.Students
            .FindAsync([studentId], ct);
        if (student is null)
            return StudentErrors.NotFound();
        
        var address = request.ToDomain(
            studentId: studentId);
        
        dbContext.Addresses.Add(address);
        await dbContext.SaveChangesAsync(ct);

        return address.ToResponse();
    }
}