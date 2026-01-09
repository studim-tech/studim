using Microsoft.AspNetCore.Mvc;
using Studim.Api.Common.Result;
using Studim.Api.Features.Auth;

namespace Studim.Api.Features.Document.Download;

public static class DownloadEndpoint
{
    public static void MapDownloadEndpoint(this IEndpointRouteBuilder app)
    {
        app.MapGet("/{documentId:long}/download", async (
            [FromRoute] long documentId,
            [FromServices] IDownloadHandler handler,
            CancellationToken ct) =>
        {
            var result = await handler.HandleAsync(documentId, ct);
            return result.ToApiResult();
        })
        .WithTags("Document")
        .Produces<DocumentDownloadResponse>()
        .Produces<ProblemResponse>(StatusCodes.Status404NotFound)
        .RequireAuthorization(AuthExtensions.Policies.CuratorOrStudent);
    }
}
