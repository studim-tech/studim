using Microsoft.AspNetCore.Mvc;
using Studim.Api.Common.Result;

namespace Studim.Api.Features.Document.CreateType;

public static class CreateDocumentTypeEndpoint
{
    public static void MapCreateDocumentTypeEndpoints(this IEndpointRouteBuilder app)
    {
        app.MapPost("/types", async (
            [FromBody] CreateDocumentTypeRequest request,
            [FromServices] ICreateDocumentTypeHandler handler,
            CancellationToken ct) =>
        {
            var result = await handler.HandleAsync(request, ct);
            return result.ToApiResult(
                createdUri: result.IsSuccess ? $"/documents/types/{result.Value.Id}" : null);
        })
        .Produces<CreateDocumentTypeResponse>(StatusCodes.Status201Created)
        .Produces<ProblemResponse>(StatusCodes.Status409Conflict);
    }
}
