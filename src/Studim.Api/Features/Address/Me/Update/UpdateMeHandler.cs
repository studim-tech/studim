using System.Security.Claims;
using FluentValidation;
using Microsoft.EntityFrameworkCore;
using Studim.Api.Common.Extensions;
using Studim.Api.Common.Result;
using Studim.Api.Infrastructure;

namespace Studim.Api.Features.Address.Me.Update;

public record UpdateMeAddressRequest(
    string? Street,
    string? City,
    string? State,
    string? ZipCode,
    string? Country);

public record UpdateMeAddressResponse(
    long Id,
    string Street,
    string City,
    string State,
    string ZipCode,
    string Country);

public interface IUpdateMeAddressHandler
{
    /// <summary>
    /// Updates an address owned by the currently authenticated student.
    /// </summary>
    Task<Result<UpdateMeAddressResponse>> HandleAsync(
        ClaimsPrincipal claims,
        long addressId,
        UpdateMeAddressRequest request,
        CancellationToken ct);
}

public class UpdateMeAddressHandler(
    IValidator<UpdateMeAddressRequest> validator,
    AppDbContext dbContext) : IUpdateMeAddressHandler
{
    public async Task<Result<UpdateMeAddressResponse>> HandleAsync(
        ClaimsPrincipal claims,
        long addressId,
        UpdateMeAddressRequest request,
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

        // Find address AND verify ownership
        var address = await dbContext.Addresses
            .FirstOrDefaultAsync(a => a.Id == addressId && a.StudentId == student.Id, ct);
        if (address is null)
            return AddressErrors.NotFound();

        address.Update(
            type: address.Type,
            street: request.Street,
            city: request.City,
            state: request.State,
            zipCode: request.ZipCode,
            country: request.Country
        );

        await dbContext.SaveChangesAsync(ct);
        return address.ToResponse();
    }
}
