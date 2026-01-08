using Microsoft.AspNetCore.Mvc;
using Studim.Api.Common.Result;
using Studim.Api.Features.Auth;

namespace Studim.Api.Features.University.Specialization.Update;

public static class UpdateSpecializationEndpoint
{
    public static void MapUpdateSpecializationEndpoint(this IEndpointRouteBuilder app)
    {
        app.MapPut("/specializations/{id:long}", async (
            [FromRoute] long id,
            [FromBody] UpdateSpecializationRequest request,
            [FromServices] IUpdateSpecializationHandler handler,
            CancellationToken ct) =>
        {
            var result = await handler.HandleAsync(id, request, ct);
            return result.ToApiResult();
        })
        .WithTags("Universities")
        .Produces<UpdateSpecializationResponse>()
        .Produces<ProblemResponse>(StatusCodes.Status400BadRequest)
        .Produces<ProblemResponse>(StatusCodes.Status404NotFound)
        .RequireAuthorization(AuthExtensions.Policies.CuratorOnly);
    }
}
