using Microsoft.AspNetCore.Mvc;
using Studim.Api.Common.Result;

namespace Studim.Api.Features.Document.CreateRequirement;

public static class CreateDocumentRequirementEndpoint
{
    public static void MapCreateDocumentRequirementEndpoints(this IEndpointRouteBuilder app)
    {
        app.MapPost("/requirements", async (
            [FromBody] CreateDocumentRequirementRequest request,
            [FromServices] ICreateDocumentRequirementHandler handler,
            CancellationToken ct) =>
        {
            var result = await handler.HandleAsync(request, ct);
            return result.ToApiResult(
                createdUri: result.IsSuccess ? $"/documents/requirements/{result.Value.Id}" : null);
        })
        .Produces<CreateDocumentRequirementResponse>(StatusCodes.Status201Created)
        .Produces<ProblemResponse>(StatusCodes.Status404NotFound);
    }
}
