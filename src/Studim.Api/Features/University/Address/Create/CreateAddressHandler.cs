using FluentValidation;
using Studim.Api.Common.Result;
using Studim.Api.Domain;
using Studim.Api.Features.Address;
using Studim.Api.Infrastructure;

namespace Studim.Api.Features.University.Address.Create;

public interface ICreateUniversityAddressHandler
{
    /// <summary>
    /// Handles the creation of a new address for a university.
    /// </summary>
    Task<Result<AddressResponse>> HandleAsync(
        long universityId,
        AddressCreateRequest request,
        CancellationToken ct);
}

public class CreateAddressHandler(
    IValidator<AddressCreateRequest> validator,
    AppDbContext dbContext) : ICreateUniversityAddressHandler
{
    public async Task<Result<AddressResponse>> HandleAsync(
        long universityId, AddressCreateRequest request, CancellationToken ct)
    {
        var validationResult = await validator.ValidateAsync(request, ct);
        if (!validationResult.IsValid)
            return validationResult.ToError();

        var university = await dbContext.Universities
            .FindAsync([universityId], ct);
        if (university is null)
            return UniversityErrors.NotFound(universityId);

        var address = request.ToDomain(
            universityId: universityId);

        dbContext.Addresses.Add(address);
        await dbContext.SaveChangesAsync(ct);

        return address.ToResponse();
    }
}
