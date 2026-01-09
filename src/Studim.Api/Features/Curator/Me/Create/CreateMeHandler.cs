using System.Security.Claims;
using FluentValidation;
using Studim.Api.Common.Extensions;
using Studim.Api.Common.Result;
using Studim.Api.Features.Auth;
using Studim.Api.Infrastructure;

namespace Studim.Api.Features.Curator.Me.Create;

public interface ICreateMeHandler
{
    /// <summary>
    /// Creates a new curator profile for the current user.
    /// </summary>
    Task<Result<CuratorResponse>> HandleAsync(
        ClaimsPrincipal claims,
        CuratorCreateRequest meRequest,
        CancellationToken ct);
}

public class CreateMeHandler(
    IValidator<CuratorCreateRequest> validator, 
    AppDbContext dbContext) : ICreateMeHandler
{
    public async Task<Result<CuratorResponse>> HandleAsync(
        ClaimsPrincipal claims,
        CuratorCreateRequest meRequest, 
        CancellationToken ct = default)
    {
        var userId = claims.TryGetUserId();
        if (userId is null)
            return AuthErrors.UserNotAuthorized();
        
        var validationResult = await validator.ValidateAsync(meRequest, ct);
        if (!validationResult.IsValid)
            return validationResult.ToError();
        
        var curator = meRequest.ToDomain(userId.Value);
        dbContext.Curators.Add(curator);
        
        await dbContext.SaveChangesAsync(ct);
        return curator.ToResponse();
    }
}
