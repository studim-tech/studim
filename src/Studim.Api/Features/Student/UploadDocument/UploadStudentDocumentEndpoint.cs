using Microsoft.AspNetCore.Mvc;
using Studim.Api.Common.Result;

namespace Studim.Api.Features.Student.UploadDocument;

public static class UploadStudentDocumentEndpoint
{
    public static void MapUploadStudentDocumentEndpoints(this IEndpointRouteBuilder app)
    {
        app.MapPost("/{studentId:long}/requirements/{requirementId:long}/documents", async (
            [FromRoute] long studentId,
            [FromRoute] long requirementId,
            IFormFileCollection files,
            [FromServices] IUploadStudentDocumentHandler handler,
            CancellationToken ct) =>
        {
            var result = await handler.HandleAsync(studentId, requirementId, files, ct);
            return result.ToApiResult(
                createdUri: result.IsSuccess ? $"/students/{studentId}/documents/{result.Value.Id}" : null);
        })
        .DisableAntiforgery()
        .Accepts<IFormFileCollection>("multipart/form-data")
        .Produces<UploadStudentDocumentResponse>(StatusCodes.Status201Created)
        .Produces<ProblemResponse>(StatusCodes.Status400BadRequest)
        .Produces<ProblemResponse>(StatusCodes.Status404NotFound);
    }
}
