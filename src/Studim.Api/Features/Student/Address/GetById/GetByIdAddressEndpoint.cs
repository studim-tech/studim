using Microsoft.AspNetCore.Mvc;
using Studim.Api.Common.Result;
using Studim.Api.Features.Address;
using Studim.Api.Features.Auth;

namespace Studim.Api.Features.Student.Address.GetById;

public static class GetByIdAddressEndpoint
{
    public static void MapGetByIdEndpoint(this IEndpointRouteBuilder app)
    {
        app.MapGet("/{studentId:long}/addresses/{id:long}", async (
            [FromRoute] long id,
            [FromRoute] long studentId,
            [FromServices] IGetByIdHandler handler,
            CancellationToken cancellationToken) =>
        {
            var address = await handler.HandleAsync(id, studentId, cancellationToken);
            return address.ToApiResult();
        })
        .WithTags("Students")
        .Produces<AddressResponse>()
        .Produces<ProblemResponse>(StatusCodes.Status404NotFound)
        .RequireAuthorization(AuthExtensions.Policies.CuratorOnly);
    }
}