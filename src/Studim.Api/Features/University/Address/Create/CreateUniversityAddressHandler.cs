using FluentValidation;
using Studim.Api.Common.Result;
using Studim.Api.Domain;
using Studim.Api.Infrastructure;

namespace Studim.Api.Features.University.Address.Create;

public record CreateUniversityAddressRequest(
    string Street,
    string City,
    string State,
    string ZipCode,
    string Country);

public record CreateUniversityAddressResponse(
    long Id,
    AddressType Type,
    string Street,
    string City,
    string State,
    string ZipCode,
    string Country);

public interface ICreateUniversityAddressHandler
{
    /// <summary>
    /// Handles the creation of a new address for a university.
    /// </summary>
    Task<Result<CreateUniversityAddressResponse>> HandleAsync(
        long universityId,
        CreateUniversityAddressRequest request,
        CancellationToken ct);
}

public class CreateUniversityAddressHandler(
    IValidator<CreateUniversityAddressRequest> validator,
    AppDbContext dbContext) : ICreateUniversityAddressHandler
{
    public async Task<Result<CreateUniversityAddressResponse>> HandleAsync(
        long universityId, CreateUniversityAddressRequest request, CancellationToken ct)
    {
        var validationResult = await validator.ValidateAsync(request, ct);
        if (!validationResult.IsValid)
            return validationResult.ToError();

        var university = await dbContext.Universities
            .FindAsync([universityId], ct);
        if (university is null)
            return UniversityErrors.NotFound();

        var address = request.ToDomain(universityId);

        dbContext.Addresses.Add(address);
        await dbContext.SaveChangesAsync(ct);

        return address.ToResponse();
    }
}
