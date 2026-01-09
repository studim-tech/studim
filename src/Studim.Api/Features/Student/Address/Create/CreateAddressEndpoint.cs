using Microsoft.AspNetCore.Mvc;
using Studim.Api.Common.Result;
using Studim.Api.Features.Address;
using Studim.Api.Features.Auth;

namespace Studim.Api.Features.Student.Address.Create;

public static class CreateAddressEndpoint
{
    public static void MapCreateAddressEndpoint(this IEndpointRouteBuilder app)
    {
        app.MapPost("/{studentId:long}/addresses", async (
            [FromServices] ICreateAddressHandler handler,
            [FromRoute] long studentId,
            [FromBody] AddressCreateRequest request,
            CancellationToken ct) =>
        {
            var result = await handler.HandleAsync(studentId, request, ct);
            return result.ToApiResult();
        })
        .WithTags("Students")
        .Produces<AddressResponse>()
        .Produces<ProblemResponse>(StatusCodes.Status400BadRequest)
        .Produces<ProblemResponse>(StatusCodes.Status404NotFound)
        .RequireAuthorization(AuthExtensions.Policies.CuratorOnly);
    }
}