using Microsoft.AspNetCore.Mvc;
using Studim.Api.Common.Result;
using Studim.Api.Features.Auth;

namespace Studim.Api.Features.Address.Update;

public static class UpdateEndpoint
{
    public static void MapUpdateAddressEndpoint(this IEndpointRouteBuilder app)
    {
        app.MapPut("/{id:long}", async (
            [FromRoute] long id,
            [FromBody] UpdateAddressRequest request,
            [FromServices] IUpdateAddressHandler handler,
            CancellationToken ct) =>
        {
            var result = await handler.HandleAsync(id, request, ct);
            return result.ToApiResult();
        })
        .WithTags("Addresses")
        .Produces<UpdateAddressResponse>()
        .Produces<ProblemResponse>(StatusCodes.Status400BadRequest)
        .Produces<ProblemResponse>(StatusCodes.Status404NotFound)
        .RequireAuthorization(AuthExtensions.Policies.CuratorOrStudent);
    }
}