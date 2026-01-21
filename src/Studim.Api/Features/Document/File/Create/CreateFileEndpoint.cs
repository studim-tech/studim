using Microsoft.AspNetCore.Mvc;
using Studim.Api.Common.Result;
using Studim.Api.Features.Auth;

namespace Studim.Api.Features.Document.File.Create;

public static class CreateFileEndpoint
{
    public static void MapCreateFileEndpoint(this IEndpointRouteBuilder app)
    {
        app.MapPost("/{documentId:long}/files", async (
            [FromRoute] long documentId,
            [FromForm] DocumentFileUploadRequest request,
            [FromServices] ICreateFileHandler handler,
            CancellationToken ct) =>
        {
            var result = await handler.HandleAsync(documentId, request, ct);
            return result.ToApiResult();
        })
        .WithTags("Document")
        .DisableAntiforgery()
        .Produces<DocumentResponse>()
        .Produces<ProblemResponse>(StatusCodes.Status400BadRequest)
        .RequireAuthorization(AuthExtensions.Policies.CuratorOnly);
    }
}