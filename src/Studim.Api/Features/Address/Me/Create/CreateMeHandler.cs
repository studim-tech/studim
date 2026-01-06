using System.Security.Claims;
using FluentValidation;
using Microsoft.EntityFrameworkCore;
using Studim.Api.Common.Extensions;
using Studim.Api.Common.Result;
using Studim.Api.Domain;
using Studim.Api.Infrastructure;

namespace Studim.Api.Features.Address.Me.Create;

public record CreateMeAddressRequest(
    AddressType Type,
    string Street,
    string City,
    string State,
    string ZipCode,
    string Country);

public record CreateMeAddressResponse(
    long Id,
    AddressType Type,
    string Street,
    string City,
    string State,
    string ZipCode,
    string Country);

public interface ICreateMeAddressHandler
{
    /// <summary>
    /// Creates a new address for the currently authenticated student.
    /// </summary>
    Task<Result<CreateMeAddressResponse>> HandleAsync(
        ClaimsPrincipal claims,
        CreateMeAddressRequest request,
        CancellationToken ct);
}

public class CreateMeAddressHandler(
    IValidator<CreateMeAddressRequest> validator,
    AppDbContext dbContext) : ICreateMeAddressHandler
{
    public async Task<Result<CreateMeAddressResponse>> HandleAsync(
        ClaimsPrincipal claims,
        CreateMeAddressRequest request,
        CancellationToken ct)
    {
        var userId = claims.TryGetUserId();
        if (userId is null)
            return AuthErrors.UserNotFound();

        var validationResult = await validator.ValidateAsync(request, ct);
        if (!validationResult.IsValid)
            return validationResult.ToError();

        var student = await dbContext.Students
            .FirstOrDefaultAsync(s => s.UserId == userId, ct);
        if (student is null)
            return StudentErrors.NotFound();

        var address = request.ToDomain(student.Id);

        dbContext.Addresses.Add(address);
        await dbContext.SaveChangesAsync(ct);

        return address.ToResponse();
    }
}
