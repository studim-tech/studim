using System.Security.Claims;
using FluentValidation;
using Studim.Api.Common.Extensions;
using Studim.Api.Common.Result;
using Studim.Api.Infrastructure;

namespace Studim.Api.Features.Curator.CreateCurator;

public record CreateCuratorRequest(
    string FirstName, 
    string LastName);

public record CreateCuratorResponse(
    long Id, 
    string FirstName, 
    string LastName);

public interface ICreateCuratorHandler
{
    /// <summary>
    /// Creates a new curator.
    /// </summary>
    Task<Result<CreateCuratorResponse>> HandleAsync(
        ClaimsPrincipal claims,
        CreateCuratorRequest request,
        CancellationToken ct);
}

public class CreateCuratorHandler(
    IValidator<CreateCuratorRequest> validator, 
    AppDbContext dbContext) : ICreateCuratorHandler
{
    public async Task<Result<CreateCuratorResponse>> HandleAsync(
        ClaimsPrincipal claims,
        CreateCuratorRequest request, 
        CancellationToken ct = default)
    {
        var validationResult = await validator.ValidateAsync(request, ct);
        if (!validationResult.IsValid)
            return validationResult.ToError();
        
        var userId = claims.TryGetUserId();
        if (userId is null)
            return AuthErrors.UserNotFound();

        var curator = request.ToDomain(userId.Value);
        dbContext.Curators.Add(curator);
        
        await dbContext.SaveChangesAsync(ct);
        return curator.ToCreateCuratorResponse();
    }
}
