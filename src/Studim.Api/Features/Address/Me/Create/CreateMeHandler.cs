using System.Security.Claims;
using FluentValidation;
using Microsoft.EntityFrameworkCore;
using Studim.Api.Common.Extensions;
using Studim.Api.Common.Result;
using Studim.Api.Features.Auth;
using Studim.Api.Features.Student;
using Studim.Api.Infrastructure;

namespace Studim.Api.Features.Address.Me.Create;

public interface ICreateMeAddressHandler
{
    /// <summary>
    /// Creates a new address for the currently authenticated student.
    /// </summary>
    Task<Result<AddressResponse>> HandleAsync(
        ClaimsPrincipal claims,
        AddressCreateRequest request,
        CancellationToken ct);
}

public class CreateMeAddressHandler(
    IValidator<AddressCreateRequest> validator,
    AppDbContext dbContext) : ICreateMeAddressHandler
{
    public async Task<Result<AddressResponse>> HandleAsync(
        ClaimsPrincipal claims,
        AddressCreateRequest request,
        CancellationToken ct)
    {
        var userId = claims.TryGetUserId();
        if (userId is null)
            return AuthErrors.UserNotAuthorized();

        var validationResult = await validator.ValidateAsync(request, ct);
        if (!validationResult.IsValid)
            return validationResult.ToError();

        var student = await dbContext.Students
            .FirstOrDefaultAsync(s => s.UserId == userId, ct);
        if (student is null)
            return StudentErrors.NotFound();

        var address = request.ToDomain(
            studentId: student.Id);

        dbContext.Addresses.Add(address);
        await dbContext.SaveChangesAsync(ct);

        return address.ToResponse();
    }
}
