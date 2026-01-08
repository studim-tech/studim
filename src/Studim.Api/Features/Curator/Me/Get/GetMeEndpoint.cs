using Microsoft.AspNetCore.Mvc;
using Studim.Api.Common.Result;
using Studim.Api.Features.Auth;

namespace Studim.Api.Features.Curator.Me.Get;

public static class GetMeEndpoint
{
    public static void MapGetMeCuratorEndpoint(this IEndpointRouteBuilder app)
    {
        app.MapGet("/me", async (
            [FromServices] IGetMeHandler handler , 
            HttpContext httpContext, 
            CancellationToken cancellationToken) =>
        {
            var response = await handler.HandleAsync(httpContext.User, cancellationToken);
            return response.ToApiResult();
        })
        .WithTags("Me")
        .Produces<CuratorDetailResponse>()
        .Produces(StatusCodes.Status404NotFound)
        .RequireAuthorization(AuthExtensions.Policies.CuratorOnly);
    }
}