using Microsoft.AspNetCore.Mvc;
using Studim.Api.Common.Result;
using Studim.Api.Features.Auth;

namespace Studim.Api.Features.Document.Me.Upload;

public static class UploadEndpoint
{
    public static void MapUploadMeEndpoint(this IEndpointRouteBuilder app)
    {
        app.MapPost("/me", async (
            [FromForm] long typeId, 
            IFormFile file,
            [FromServices] IUploadHandler handler,
            HttpContext httpContext,
            CancellationToken ct) =>
        {
            var request = new DocumentUploadRequest(typeId, file);
            var result = await handler.HandleAsync(httpContext.User, request, ct);
            return result.ToApiResult(
                createdUri: result.IsSuccess ? $"/documents/{result.Value.Id}" : null);
        })
        .DisableAntiforgery()
        .WithTags("Me")
        .Produces<DocumentResponse>(StatusCodes.Status201Created)
        .Produces<ProblemResponse>(StatusCodes.Status400BadRequest)
        .Produces<ProblemResponse>(StatusCodes.Status404NotFound)
        .RequireAuthorization(AuthExtensions.Policies.StudentOnly);
    }
}
