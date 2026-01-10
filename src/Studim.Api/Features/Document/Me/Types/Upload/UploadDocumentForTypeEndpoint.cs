using System.Security.Claims;
using Microsoft.AspNetCore.Mvc;
using Studim.Api.Common.Result;
using Studim.Api.Features.Auth;
using Studim.Api.Features.Document.Me.Upload;

namespace Studim.Api.Features.Document.Me.Types.Upload;

public static class UploadDocumentForTypeEndpoint
{
    public static void MapUploadTypesMeEndpoint(this IEndpointRouteBuilder app)
    {
        app.MapPut("/types/{typeId:long}/me", async (
            [FromRoute] long typeId, 
            IFormFileCollection files,
            [FromServices] IUploadHandler handler,
            ClaimsPrincipal claims,
            CancellationToken ct) =>
        {
            var request = new DocumentUploadRequest(typeId, files);
            var result = await handler.HandleAsync(claims, request, ct);
            return result.ToApiResult();
        })
        .DisableAntiforgery()
        .WithTags("Me")
        .Produces<DocumentResponse>()
        .Produces<ProblemResponse>(StatusCodes.Status400BadRequest)
        .Produces<ProblemResponse>(StatusCodes.Status404NotFound)
        .RequireAuthorization(AuthExtensions.Policies.StudentOnly);
    }
}
