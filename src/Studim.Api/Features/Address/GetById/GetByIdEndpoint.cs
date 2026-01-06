using Microsoft.AspNetCore.Mvc;
using Studim.Api.Common.Result;
using Studim.Api.Features.Auth;

namespace Studim.Api.Features.Address.GetById;

public static class GetByIdEndpoint
{
    public static void MapGetByIdEndpoint(this IEndpointRouteBuilder app)
    {
        app.MapGet("/{id:long}", async (
            [FromRoute] long id,
            [FromServices] IGetByIdHandler handler,
            CancellationToken cancellationToken) =>
        {
            var address = await handler.HandleAsync(id, cancellationToken);
            return address.ToApiResult();
        })
        .WithTags("Addresses")
        .Produces<GetByIdAddressResponse>()
        .Produces<ProblemResponse>(StatusCodes.Status404NotFound)
        .RequireAuthorization(AuthExtensions.Policies.CuratorOrStudent);
    }
}