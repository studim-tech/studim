using Studim.Api.Common.Result;

namespace Studim.Api.Features.Document.UpdateState;

public static class UpdateDocumentStateEndpoint
{
    public static void MapUpdateDocumentStateEndpoints(this IEndpointRouteBuilder app)
    {
        app.MapPatch("/{documentId:long}/state", async (
            long documentId,
            UpdateDocumentStateRequest request,
            IUpdateDocumentStateHandler handler,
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
