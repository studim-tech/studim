using System.Security.Claims;
using FluentValidation;
using Studim.Api.Common.Extensions;
using Studim.Api.Common.Result;
using Studim.Api.Infrastructure;

namespace Studim.Api.Features.Curator.Me.Create;

public record CreateMeRequest(
    string FirstName, 
    string LastName);

public record CreateMeResponse(
    long Id, 
    string FirstName, 
    string LastName);

public interface ICreateMeHandler
{
    /// <summary>
    /// Creates a new curator profile for the current user.
    /// </summary>
    Task<Result<CreateMeResponse>> HandleAsync(
        ClaimsPrincipal claims,
        CreateMeRequest meRequest,
        CancellationToken ct);
}

public class CreateMeHandler(
    IValidator<CreateMeRequest> validator, 
    AppDbContext dbContext) : ICreateMeHandler
{
    public async Task<Result<CreateMeResponse>> HandleAsync(
        ClaimsPrincipal claims,
        CreateMeRequest meRequest, 
        CancellationToken ct = default)
    {
        var userId = claims.TryGetUserId();
        if (userId is null)
            return AuthErrors.UserNotFound();
        
        var validationResult = await validator.ValidateAsync(meRequest, ct);
        if (!validationResult.IsValid)
            return validationResult.ToError();
        
        var curator = meRequest.ToDomain(userId.Value);
        dbContext.Curators.Add(curator);
        
        await dbContext.SaveChangesAsync(ct);
        return curator.ToResponse();
    }
}
