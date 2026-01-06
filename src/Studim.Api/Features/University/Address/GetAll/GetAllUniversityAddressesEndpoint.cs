using Microsoft.AspNetCore.Mvc;
using Studim.Api.Common.Result;
using Studim.Api.Features.Auth;

namespace Studim.Api.Features.University.Address.GetAll;

public static class GetAllUniversityAddressesEndpoint
{
    public static void MapGetAllUniversityAddressesEndpoint(this IEndpointRouteBuilder app)
    {
        app.MapGet("/{universityId:long}/addresses", async (
            [FromRoute] long universityId,
            [FromServices] IGetAllUniversityAddressesHandler handler,
            CancellationToken ct) =>
        {
            var result = await handler.HandleAsync(universityId, ct);
            return result.ToApiResult();
        })
        .WithTags("Universities")
        .Produces<IEnumerable<GetUniversityAddressResponse>>()
        .Produces<ProblemResponse>(StatusCodes.Status404NotFound)
        .RequireAuthorization(AuthExtensions.Policies.CuratorOnly);
    }
}
