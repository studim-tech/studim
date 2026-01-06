using Microsoft.AspNetCore.Mvc;
using Studim.Api.Common.Result;

namespace Studim.Api.Features.Auth.Logout;

public static class LogoutEndpoint
{
    public static void MapLogoutEndpoint(this IEndpointRouteBuilder app)
    {
        app.MapPost("/logout", async (
            [FromServices] ILogoutHandler handler,
            HttpContext httpContext) =>
        {
            var result = await handler.HandleAsync(httpContext);
            return result.ToApiResult();
        })
        .Produces<LogoutResponse>()
        .Produces<ProblemResponse>(StatusCodes.Status400BadRequest)
        .RequireAuthorization();
    }
}
