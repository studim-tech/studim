using Microsoft.AspNetCore.Mvc;
using Studim.Api.Common.Result;
using Studim.Api.Features.Address;
using Studim.Api.Features.Auth;

namespace Studim.Api.Features.Student.Address.GetById;

public static class GetByIdAddressEndpoint
{
    public static void MapGetByIdAddressEndpoint(this IEndpointRouteBuilder app)
    {
        app.MapGet("/{studentId:long}/addresses/{addressId:long}", async (
            [FromRoute] long studentId,
            [FromRoute] long addressId,
            [FromServices] IGetByIdAddressHandler addressHandler,
            CancellationToken cancellationToken) =>
        {
            var address = await addressHandler.HandleAsync(studentId, addressId, cancellationToken);
            return address.ToApiResult();
        })
        .WithTags("Students")
        .Produces<AddressResponse>()
        .Produces<ProblemResponse>(StatusCodes.Status404NotFound)
        .RequireAuthorization(AuthExtensions.Policies.CuratorOnly);
    }
}