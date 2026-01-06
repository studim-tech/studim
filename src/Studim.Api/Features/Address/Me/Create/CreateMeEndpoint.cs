using Microsoft.AspNetCore.Mvc;
using Studim.Api.Common.Result;
using Studim.Api.Features.Auth;

namespace Studim.Api.Features.Address.Me.Create;

public static class CreateMeEndpoint
{
    public static void MapCreateMeAddressEndpoint(this IEndpointRouteBuilder app)
    {
        app.MapPost("/me", async (
            [FromServices] ICreateMeAddressHandler handler,
            [FromBody] CreateMeAddressRequest request,
            HttpContext httpContext,
            CancellationToken ct) =>
        {
            var result = await handler.HandleAsync(httpContext.User, request, ct);
            return result.ToApiResult(
                createdUri: result.IsSuccess ? $"/addresses/{result.Value.Id}" : null);
        })
        .WithTags("Me")
        .Produces<CreateMeAddressResponse>(StatusCodes.Status201Created)
        .Produces<ProblemResponse>(StatusCodes.Status400BadRequest)
        .Produces<ProblemResponse>(StatusCodes.Status404NotFound)
        .RequireAuthorization(AuthExtensions.Policies.StudentOnly);
    }
}
