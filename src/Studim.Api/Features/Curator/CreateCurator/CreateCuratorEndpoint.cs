using Microsoft.AspNetCore.Mvc;
using Studim.Api.Common.Result;

namespace Studim.Api.Features.Curator.CreateCurator;

public static class CreateCuratorEndpoint
{
    public static void MapCreateCuratorEndpoint(this IEndpointRouteBuilder app)
    {
        app.MapPost("/", async (
            [FromBody] CreateCuratorRequest request, 
            [FromServices] ICreateCuratorHandler handler,
            HttpContext httpContext,
            CancellationToken ct) =>
        {
            var result = await handler.HandleAsync(httpContext.User, request, ct);
            return result.ToApiResult(
                createdUri: result.IsSuccess ? $"/curators/{result.Value.Id}" : null);
        })
        .Produces<CreateCuratorResponse>(StatusCodes.Status201Created)
        .Produces<ProblemResponse>(StatusCodes.Status400BadRequest);
    }
}
