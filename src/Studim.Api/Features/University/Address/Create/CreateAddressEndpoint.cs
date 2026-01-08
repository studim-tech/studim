using Microsoft.AspNetCore.Mvc;
using Studim.Api.Common.Result;
using Studim.Api.Features.Address;
using Studim.Api.Features.Auth;

namespace Studim.Api.Features.University.Address.Create;

public static class CreateAddressEndpoint
{
    public static void MapCreateUniversityAddressEndpoint(this IEndpointRouteBuilder app)
    {
        app.MapPost("/{universityId:long}/addresses", async (
            [FromServices] ICreateUniversityAddressHandler handler,
            [FromRoute] long universityId,
            [FromBody] AddressCreateRequest request,
            CancellationToken ct) =>
        {
            var result = await handler.HandleAsync(universityId, request, ct);
            return result.ToApiResult(
                createdUri: result.IsSuccess ? $"/addresses/{result.Value.Id}" : null);
        })
        .WithTags("Universities")
        .Produces<AddressResponse>(StatusCodes.Status201Created)
        .Produces<ProblemResponse>(StatusCodes.Status400BadRequest)
        .Produces<ProblemResponse>(StatusCodes.Status404NotFound)
        .RequireAuthorization(AuthExtensions.Policies.CuratorOnly);
    }
}
