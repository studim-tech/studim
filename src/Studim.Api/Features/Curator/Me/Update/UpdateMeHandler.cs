using System.Security.Claims;
using FluentValidation;
using Microsoft.EntityFrameworkCore;
using Studim.Api.Common.Extensions;
using Studim.Api.Common.Result;
using Studim.Api.Infrastructure;

namespace Studim.Api.Features.Curator.Me.Update;

public record UpdateMeRequest(
    string? FirstName,
    string? LastName
);

public record UpdateMeResponse(
    long CuratorId,
    string FirstName,
    string LastName
);

public interface IUpdateMeHandler
{
    /// <summary>
    /// Handles the update of the authenticated curator's profile information.
    /// </summary>
    /// <param name="claims"></param>
    /// <param name="request"></param>
    /// <param name="ct"></param>
    /// <returns></returns>
    Task<Result<UpdateMeResponse>> HandleAsync(
        ClaimsPrincipal claims,
        UpdateMeRequest request, 
        CancellationToken ct);
}
public class UpdateMeHandler(
    IValidator<UpdateMeRequest> validator,
    AppDbContext dbContext) : IUpdateMeHandler
{
    public async Task<Result<UpdateMeResponse>> HandleAsync(
        ClaimsPrincipal claims, UpdateMeRequest request, CancellationToken ct)
    {
        var userId = claims.TryGetUserId();
        if (userId is null)
            return AuthErrors.UserNotFound();
        
        var validationResult = await validator.ValidateAsync(request, ct);
        if (!validationResult.IsValid)
            return validationResult.ToError();
        
        var curator = await dbContext.Curators
            .FirstOrDefaultAsync(s => s.UserId == userId, ct);
        if (curator is null)
            return CuratorErrors.NotFound();
        
        curator.Update( 
            firstName: request.FirstName ?? curator.FirstName,
            lastName: request.LastName ?? curator.LastName 
        );
        await dbContext.SaveChangesAsync(ct);
        return curator.ToResponse();
    }
}