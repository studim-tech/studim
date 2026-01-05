using Microsoft.AspNetCore.Mvc;
using Studim.Api.Common.Result;

namespace Studim.Api.Features.User.Me.Get;

public static class GetMeEndpoint
{   
    public static void MapGetMeEndpoint(this IEndpointRouteBuilder app)
    {
        app.MapGet("/me", async (
            [FromServices] IGetMeHandler handler,
            HttpContext httpContext,
            CancellationToken ct) =>
        {
            var result = await handler.HandleAsync(httpContext.User, ct);
            return result.ToApiResult();
        })
        .WithTags("Me")
        .Produces<GetMeUserResponse>()
        .Produces<ProblemResponse>(StatusCodes.Status401Unauthorized)
        .Produces<ProblemResponse>(StatusCodes.Status404NotFound);
    }
}