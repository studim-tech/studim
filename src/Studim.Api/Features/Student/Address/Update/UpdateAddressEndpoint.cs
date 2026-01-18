using Microsoft.AspNetCore.Mvc;
using Studim.Api.Common.Result;
using Studim.Api.Features.Address;
using Studim.Api.Features.Auth;

namespace Studim.Api.Features.Student.Address.Update;

public static class UpdateAddressEndpoint
{
    public static void MapUpdateAddressEndpoint(this IEndpointRouteBuilder app)
    {
        app.MapPut("/{studentId:long}/addresses/{addressId:long}", async (
            [FromRoute] long studentId,
            [FromRoute] long addressId,
            [FromBody] AddressUpdateRequest request,
            [FromServices] IUpdateAddressHandler handler,
            CancellationToken ct) =>
        {
            var result = await handler.HandleAsync(addressId, studentId, request, ct);
            return result.ToApiResult();
        })
        .WithTags("Students")
        .Produces<AddressResponse>()
        .Produces<ProblemResponse>(StatusCodes.Status400BadRequest)
        .Produces<ProblemResponse>(StatusCodes.Status404NotFound)
        .RequireAuthorization(AuthExtensions.Policies.CuratorOnly);
    }
}