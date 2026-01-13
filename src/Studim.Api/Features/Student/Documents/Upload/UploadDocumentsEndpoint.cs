using Microsoft.AspNetCore.Mvc;
using Studim.Api.Common.Result;
using Studim.Api.Features.Auth;
using Studim.Api.Features.Document;

namespace Studim.Api.Features.Student.Documents.Upload;

public static class UploadDocumentsEndpoint
{
    public static void MapUploadDocumentsEndpoint(this IEndpointRouteBuilder app)
    {
        app.MapPut("{studentId:long}/documents/types/{typeId:long}", async (
            [FromRoute] long studentId,
            [FromRoute] long typeId,
            IFormFileCollection files,
            [FromServices] IUploadDocumentsHandler handler,
            CancellationToken ct) =>
        {
            var request = new DocumentUploadRequest(typeId, files);
            var result = await handler.HandleAsync(studentId, request, ct);
            return result.ToApiResult();
        })
        .DisableAntiforgery()
        .WithTags("Students")
        .Produces<DocumentResponse>()
        .Produces<ProblemResponse>(StatusCodes.Status400BadRequest)
        .Produces<ProblemResponse>(StatusCodes.Status404NotFound)
        .RequireAuthorization(AuthExtensions.Policies.CuratorOnly);
    }
}
