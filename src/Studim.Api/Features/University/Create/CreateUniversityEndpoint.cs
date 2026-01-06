using Microsoft.AspNetCore.Mvc;
using Studim.Api.Common.Result;
using Studim.Api.Features.Auth;

namespace Studim.Api.Features.University.Create;

public static class CreateUniversityEndpoint
{
    public static void MapCreateUniversityEndpoint(this IEndpointRouteBuilder app)
    {
        app.MapPost("/", async (
            [FromServices] ICreateUniversityHandler handler,
            [FromBody] CreateUniversityRequest request,
            CancellationToken ct) =>
        {
            var result = await handler.HandleAsync(request, ct);
            return result.ToApiResult(
                createdUri: result.IsSuccess ? $"/universities/{result.Value.Id}" : null);
        })
        .WithTags("Universities")
        .Produces<CreateUniversityResponse>(StatusCodes.Status201Created)
        .Produces<ProblemResponse>(StatusCodes.Status400BadRequest)
        .RequireAuthorization(AuthExtensions.Policies.CuratorOnly);
    }
}
