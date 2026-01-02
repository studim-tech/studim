using Microsoft.AspNetCore.Mvc;
using Studim.Api.Common.Result;

namespace Studim.Api.Features.Document.GetState;

public static class GetDocumentStateEndpoint
{
    public static void MapGetDocumentStateEndpoints(this IEndpointRouteBuilder app)
    {
        app.MapGet("/{documentId:long}/states/next", async (
            [FromRoute] long documentId,
            [FromServices] IGetDocumentStateHandler handler,
            CancellationToken ct) =>
        {
            var result = await handler.HandleAvailableAsync(documentId, ct);
            return result.ToApiResult();
        })
        .Produces<GetAvailableStatesResponse>()
        .Produces<ProblemResponse>(StatusCodes.Status404NotFound);
        
        app.MapGet("/{documentId:long}/states/history", async (
            [FromRoute] long documentId,
            [FromServices] IGetDocumentStateHandler handler,
            CancellationToken ct) =>
        {
            var result = await handler.HandleHistoryAsync(documentId, ct);
            return result.ToApiResult();
        })
        .Produces<GetHistoryStatesResponse>()
        .Produces<ProblemResponse>(StatusCodes.Status404NotFound);
    }
}