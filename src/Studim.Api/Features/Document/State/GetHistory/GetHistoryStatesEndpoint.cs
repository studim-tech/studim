using Microsoft.AspNetCore.Mvc;
using Studim.Api.Common.Result;
using Studim.Api.Features.Auth;

namespace Studim.Api.Features.Document.State.GetHistory;

public static class GetHistoryStatesEndpoint
{
    public static void MapGetHistoryStateEndpoint(this IEndpointRouteBuilder app)
    {
        app.MapGet("/{documentId:long}/states/history", async (
            [FromRoute] long documentId,
            [FromServices] IGetHistoryStateMapper handler,
            CancellationToken ct) =>
        {
            var result = await handler.HandleAsync(documentId, ct);
            return result.ToApiResult();
        })
        .WithTags("Document")
        .Produces<DocumentStateHistoryResponse>()
        .Produces<ProblemResponse>(StatusCodes.Status404NotFound)
        .RequireAuthorization(AuthExtensions.Policies.CuratorOrStudent);
    }
}