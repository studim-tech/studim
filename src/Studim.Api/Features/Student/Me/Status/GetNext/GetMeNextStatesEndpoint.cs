using Microsoft.AspNetCore.Mvc;
using Studim.Api.Common.Result;
using Studim.Api.Features.Auth;
using Studim.Api.Features.Student.Status.GetNext;

namespace Studim.Api.Features.Student.Me.Status.GetNext;

public static class GetMeNextStatesEndpoint
{
    public static void MapGetMeNextStatesEndpoint(this IEndpointRouteBuilder app)
    {
        app.MapGet("/me/statuses/next", async (
            [FromServices] IGetMeNextStatesHandler handler,
            HttpContext httpContext,
            CancellationToken ct) =>
        {
            var result = await handler.HandleAsync(httpContext.User, ct);
            return result.ToApiResult();
        })
        .WithTags("Me")
        .Produces<GetNextStudentStatusesResponse>()
        .Produces<ProblemResponse>(StatusCodes.Status401Unauthorized)
        .Produces<ProblemResponse>(StatusCodes.Status404NotFound)
        .RequireAuthorization(AuthExtensions.Policies.StudentOnly);
    }
}
