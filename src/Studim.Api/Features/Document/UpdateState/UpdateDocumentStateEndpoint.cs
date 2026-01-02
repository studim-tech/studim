using Microsoft.AspNetCore.Mvc;
using Studim.Api.Common.Result;

namespace Studim.Api.Features.Document.UpdateState;

public static class UpdateDocumentStateEndpoint
{
    public static void MapUpdateDocumentStateEndpoints(this IEndpointRouteBuilder app)
    {
        app.MapPatch("/{documentId:long}/states", async (
            [FromRoute] long documentId,
            [FromBody] UpdateDocumentStateRequest request,
            [FromServices] IUpdateDocumentStateHandler handler,
            CancellationToken ct) =>
        {
            var result = await handler.HandleAsync(documentId, request, ct);
            return result.ToApiResult();
        })
        .Produces<UpdateDocumentStateResponse>()
        .Produces<ProblemResponse>(StatusCodes.Status400BadRequest)
        .Produces<ProblemResponse>(StatusCodes.Status404NotFound);
    }
}
