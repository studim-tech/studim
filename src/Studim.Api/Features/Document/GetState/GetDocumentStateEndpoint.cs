using Microsoft.AspNetCore.Mvc;
using Studim.Api.Common.Result;

namespace Studim.Api.Features.Document.GetState;

public static class GetDocumentStateEndpoint
{
    public static void MapGetDocumentStateEndpoints(this IEndpointRouteBuilder app)
    {
        app.MapGet("/{documentId:long}/states", async (
            [FromRoute] long documentId,
            [FromServices] IGetDocumentStateHandler handler,
            CancellationToken ct) =>
        {
            var result = await handler.HandleAsync(documentId, ct);
            return result.ToApiResult();
        })
        .Produces<GetAvailableStatesResponse>()
        .Produces<ProblemResponse>(StatusCodes.Status404NotFound);
    }
}