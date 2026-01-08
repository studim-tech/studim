using Microsoft.AspNetCore.Mvc;
using Studim.Api.Common.Result;
using Studim.Api.Features.Address;
using Studim.Api.Features.Auth;

namespace Studim.Api.Features.Student.Address.GetAll;

public static class GetAllAddressesEndpoint
{
    public static void MapGetAllAddressesEndpoint(this IEndpointRouteBuilder app)
    {
        app.MapGet("/{studentId:long}/addresses", async (
            [FromRoute] long studentId,
            [FromServices] IGetAllAddressesHandler handler,
            CancellationToken ct) =>
        {
            var result = await handler.HandleAsync(studentId, ct);
            return result.ToApiResult();
        })
        .WithTags("Students")
        .Produces<IEnumerable<AddressListItem>>()
        .Produces<ProblemResponse>(StatusCodes.Status404NotFound)
        .RequireAuthorization(AuthExtensions.Policies.CuratorOnly);
    }
}
