using Microsoft.AspNetCore.Mvc;
using Studim.Api.Common.Result;

namespace Studim.Api.Features.Document.Type.Create;

public static class CreateTypeEndpoint
{
    public static void MapCreateTypeEndpoint(this IEndpointRouteBuilder app)
    {
        app.MapPost("/types", async (
            [FromBody] CreateTypeRequest request,
            [FromServices] ICreateTypeHandler handler,
            CancellationToken ct) =>
        {
            var result = await handler.HandleAsync(request, ct);
            return result.ToApiResult(
                createdUri: result.IsSuccess ? $"/documents/types/{result.Value.Id}" : null);
        })
        .WithTags("Document")
        .Produces<CreateTypeResponse>(StatusCodes.Status201Created)
        .Produces<ProblemResponse>(StatusCodes.Status409Conflict);
    }
}
