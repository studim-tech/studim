using Microsoft.AspNetCore.Mvc;
using Studim.Api.Common.Result;
using Studim.Api.Features.Auth;

namespace Studim.Api.Features.Document.Me.Create;

public static class CreateMeEndpoint
{
    public static void MapCreateMeEndpoint(this IEndpointRouteBuilder app)
    {
        app.MapPost("/me", async (
            [FromForm] CreateDocumentRequest request,
            [FromServices] ICreateMeHandler handler,
            HttpContext httpContext,
            CancellationToken ct) =>
        {
            var result = await handler.HandleAsync(httpContext.User, request, ct);
            return result.ToApiResult();
        })
        .WithTags("Me")
        .DisableAntiforgery()
        .Produces<DocumentResponse>()
        .Produces<DocumentResponse>(StatusCodes.Status201Created)
        .Produces<ProblemResponse>(StatusCodes.Status400BadRequest)
        .RequireAuthorization(AuthExtensions.Policies.StudentOnly);
    }
}
