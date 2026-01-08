using Microsoft.AspNetCore.Mvc;
using Studim.Api.Common.Result;
using Studim.Api.Features.Auth;

namespace Studim.Api.Features.Curator.Me.Update;

public static class UpdateMeEndpoint
{
    public static IEndpointRouteBuilder MapUpdateMeEndpoint(this IEndpointRouteBuilder endpoints)
    {
        endpoints.MapPut("/me", async (
            [FromServices] IUpdateMeHandler handler,
            [FromBody] CuratorUpdateRequest request,
            HttpContext httpContext,
            CancellationToken ct) =>
        {
            var result = await handler.HandleAsync(httpContext.User, request, ct);
            return result.ToApiResult();
        })
        .WithTags("Me")
        .Produces<CuratorResponse>()
        .Produces<ProblemResponse>(StatusCodes.Status400BadRequest)
        .RequireAuthorization(AuthExtensions.Policies.CuratorOnly);
        return endpoints;
    }
}