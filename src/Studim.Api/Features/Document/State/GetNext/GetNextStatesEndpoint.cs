using Microsoft.AspNetCore.Mvc;
using Studim.Api.Common.Result;
using Studim.Api.Features.Auth;

namespace Studim.Api.Features.Document.State.GetNext;

public static class GetNextStatesEndpoint
{
    public static void MapGetNextStatesEndpoint(this IEndpointRouteBuilder app)
    {
        app.MapGet("/{documentId:long}/states/next", async (
            [FromRoute] long documentId,
            [FromServices] IGetNextStateHandler handler,
            CancellationToken ct) =>
        {
            var result = await handler.HandleAsync(documentId, ct);
            return result.ToApiResult();
        })
        .WithTags("Document")
        .Produces<DocumentStateNextResponse>()
        .Produces<ProblemResponse>(StatusCodes.Status404NotFound)
        .RequireAuthorization(AuthExtensions.Policies.CuratorOnly);
    }
}