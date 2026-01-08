using Microsoft.AspNetCore.Mvc;
using Studim.Api.Common.Result;
using Studim.Api.Features.Auth;

namespace Studim.Api.Features.Document.State.Update;

public static class UpdateStateEndpoint
{
    public static void MapUpdateStateEndpoint(this IEndpointRouteBuilder app)
    {
        app.MapPatch("/{documentId:long}/states", async (
            [FromRoute] long documentId,
            [FromBody] DocumentStateUpdateRequest request,
            [FromServices] IUpdateStateHandler handler,
            CancellationToken ct) =>
        {
            var result = await handler.HandleAsync(documentId, request, ct);
            return result.ToApiResult();
        })
        .WithTags("Document")
        .Produces<DocumentStateUpdateResponse>()
        .Produces<ProblemResponse>(StatusCodes.Status400BadRequest)
        .Produces<ProblemResponse>(StatusCodes.Status404NotFound)
        .RequireAuthorization(AuthExtensions.Policies.CuratorOnly);
    }
}
