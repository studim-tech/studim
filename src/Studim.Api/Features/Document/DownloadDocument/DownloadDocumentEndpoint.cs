using Microsoft.AspNetCore.Mvc;
using Studim.Api.Common.Result;

namespace Studim.Api.Features.Document.DownloadDocument;

public static class DownloadDocumentEndpoint
{
    public static void MapDownloadDocumentEndpoints(this IEndpointRouteBuilder app)
    {
        app.MapGet("/blobs/{blobId:long}/download", async (
            [FromRoute] long blobId,
            [FromServices] IDownloadDocumentHandler handler,
            CancellationToken ct) =>
        {
            var result = await handler.DownloadAsync(blobId, ct);
            if (!result.IsSuccess)
                return result.ToApiResult();

            var response = result.Value;
            return Results.File(
                response.Content,
                response.ContentType,
                response.FileName);
        })
        .Produces<FileStreamResult>(StatusCodes.Status200OK)
        .Produces<ProblemResponse>(StatusCodes.Status404NotFound);

        app.MapGet("/blobs/{blobId:long}/url", async (
            [FromRoute] long blobId,
            [FromQuery] int? expiresInMinutes,
            [FromServices] IDownloadDocumentHandler handler,
            CancellationToken ct) =>
        {
            var expiresIn = expiresInMinutes.HasValue
                ? TimeSpan.FromMinutes(expiresInMinutes.Value)
                : (TimeSpan?)null;

            var result = await handler.GetDownloadUrlAsync(blobId, expiresIn, ct);
            return result.ToApiResult();
        })
        .Produces<DownloadUrlResponse>()
        .Produces<ProblemResponse>(StatusCodes.Status404NotFound);
    }
}
