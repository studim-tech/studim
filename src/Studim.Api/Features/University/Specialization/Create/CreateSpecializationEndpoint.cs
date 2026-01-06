using Microsoft.AspNetCore.Mvc;
using Studim.Api.Common.Result;
using Studim.Api.Features.Auth;

namespace Studim.Api.Features.University.Specialization.Create;

public static class CreateSpecializationEndpoint
{
    public static void MapCreateSpecializationEndpoint(this IEndpointRouteBuilder app)
    {
        app.MapPost("/{universityId:long}/specializations", async (
            [FromServices] ICreateSpecializationHandler handler,
            [FromRoute] long universityId,
            [FromBody] CreateUniversitySpecializationRequest request,
            CancellationToken ct) =>
        {
            var result = await handler.HandleAsync(universityId, request, ct);
            return result.ToApiResult(
                createdUri: result.IsSuccess ? $"/specializations/{result.Value.Id}" : null);
        })
        .WithTags("Universities")
        .Produces<CreateUniversitySpecializationResponse>(StatusCodes.Status201Created)
        .Produces<ProblemResponse>(StatusCodes.Status400BadRequest)
        .Produces<ProblemResponse>(StatusCodes.Status404NotFound)
        .RequireAuthorization(AuthExtensions.Policies.CuratorOnly);
    }
}
