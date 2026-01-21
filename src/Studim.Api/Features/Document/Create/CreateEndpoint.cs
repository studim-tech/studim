using Microsoft.AspNetCore.Mvc;
using Studim.Api.Common.Result;
using Studim.Api.Features.Auth;

namespace Studim.Api.Features.Document.Create;

public static class CreateEndpoint
{
    public static void MapCreateEndpoint(this IEndpointRouteBuilder app)
    {
        app.MapPost("/", async (
            [FromForm] CreateDocumentDetailedRequest detailedRequest,
            [FromServices] ICreateHandler handler,
            HttpContext httpContext,
            CancellationToken ct) =>
        {
            var result = await handler.HandleAsync(httpContext.User, detailedRequest, ct);
            return result.ToApiResult();
        })
        .WithTags("Document")
        .DisableAntiforgery()
        .Produces<DocumentResponse>(StatusCodes.Status201Created)
        .Produces<ProblemResponse>(StatusCodes.Status400BadRequest)
        .RequireAuthorization(AuthExtensions.Policies.CuratorOnly);
    }
}
