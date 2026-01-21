using Microsoft.AspNetCore.Mvc;
using Studim.Api.Common.Result;
using Studim.Api.Features.Auth;

namespace Studim.Api.Features.Document.File.GetAll;

public static class GetAllFilesEndpoint
{
    public static void MapGetAllFilesEndpoint(this IEndpointRouteBuilder app)
    {
        app.MapGet("/{documentId:long}/files", async (
            [FromRoute] long documentId,
            [FromServices] IGetAllFilesHandler handler,
            CancellationToken ct) =>
        {
            var result = await handler.HandleAsync(documentId, ct);
            return result.ToApiResult();
        })
        .WithTags("Document")
        .Produces<IReadOnlyList<DocumentFileResponse>>()
        .Produces<ProblemResponse>(StatusCodes.Status404NotFound)
        .RequireAuthorization(AuthExtensions.Policies.CuratorOnly);
    }
}
