using Microsoft.AspNetCore.Mvc;
using Studim.Api.Common.Result;
using Studim.Api.Features.Auth;

namespace Studim.Api.Features.Document.File.Delete;

public static class DeleteFileEndpoint
{
    public static void MapDeleteFileEndpoint(this IEndpointRouteBuilder app)
    {
        app.MapDelete("/{documentId:long}/files/{fileId:long}", async (
            [FromRoute] long documentId,
            [FromRoute] long fileId,
            [FromServices] IDeleteFileHandler fileHandler,
            HttpContext httpContext,
            CancellationToken ct) =>
        {
            var result = await fileHandler.HandleAsync(httpContext.User, documentId, fileId, ct);
            return result.IsSuccess;
        })
        .WithTags("Document")
        .Produces(StatusCodes.Status204NoContent)
        .Produces<ProblemResponse>(StatusCodes.Status404NotFound)
        .Produces<ProblemResponse>(StatusCodes.Status403Forbidden)
        .RequireAuthorization(AuthExtensions.Policies.CuratorOnly);
    }
}
