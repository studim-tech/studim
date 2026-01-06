using Microsoft.AspNetCore.Mvc;
using Studim.Api.Common.Result;
using Studim.Api.Features.Auth;

namespace Studim.Api.Features.University.Update;

public static class UpdateUniversityEndpoint
{
    public static void MapUpdateUniversityEndpoint(this IEndpointRouteBuilder app)
    {
        app.MapPut("/{id:long}", async (
            [FromRoute] long id,
            [FromBody] UpdateUniversityRequest request,
            [FromServices] IUpdateUniversityHandler handler,
            CancellationToken ct) =>
        {
            var result = await handler.HandleAsync(id, request, ct);
            return result.ToApiResult();
        })
        .WithTags("Universities")
        .Produces<UpdateUniversityResponse>()
        .Produces<ProblemResponse>(StatusCodes.Status400BadRequest)
        .Produces<ProblemResponse>(StatusCodes.Status404NotFound)
        .RequireAuthorization(AuthExtensions.Policies.CuratorOnly);
    }
}
