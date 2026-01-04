using Microsoft.AspNetCore.Mvc;
using Studim.Api.Common.Result;

namespace Studim.Api.Features.Auth.GoogleLogin;

public static class GoogleLoginEndpoint
{
    public static void MapGoogleLoginEndpoint(this IEndpointRouteBuilder app)
    {
        app.MapGet("/google/login", (
            [FromServices] IGoogleLoginHandler handler,
            HttpContext httpContext,
            string? returnUrl) 
                => handler.HandleLoginAsync(httpContext, returnUrl))
        .Produces(StatusCodes.Status302Found)
        .Produces<ProblemResponse>(StatusCodes.Status400BadRequest)
        .AllowAnonymous();
        
        app.MapGet("/google/callback", async (
                [FromServices] IGoogleLoginHandler handler,
                HttpContext httpContext) 
                    => await handler.HandleCallbackAsync(httpContext))
            .Produces(StatusCodes.Status302Found)
            .Produces<ProblemResponse>(StatusCodes.Status400BadRequest)
            .AllowAnonymous();
    }
}
