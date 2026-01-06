using Microsoft.AspNetCore.Mvc;
using Studim.Api.Common.Result;
using Studim.Api.Features.Auth;

namespace Studim.Api.Features.Specialization.Update;

public static class UpdateEndpoint
{
    public static void MapUpdateEndpoint(this IEndpointRouteBuilder app)
    {
        app.MapPut("/{id:long}", async (
            [FromRoute] long id,
            [FromBody] UpdateSpecializationRequest request,
            [FromServices] IUpdateHandler handler,
            CancellationToken ct) =>
        {
            var result = await handler.HandleAsync(id, request, ct);
            return result.ToApiResult();
        })
        .WithTags("Specializations")
        .Produces<UpdateSpecializationResponse>()
        .Produces<ProblemResponse>(StatusCodes.Status400BadRequest)
        .Produces<ProblemResponse>(StatusCodes.Status404NotFound)
        .RequireAuthorization(AuthExtensions.Policies.CuratorOnly);
    }
}
