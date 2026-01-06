using Microsoft.AspNetCore.Mvc;
using Studim.Api.Common.Result;
using Studim.Api.Features.Auth;
using Studim.Api.Features.Student.Status.GetHistory;

namespace Studim.Api.Features.Student.Me.Status.GetHistory;

public static class GetMeHistoryEndpoint
{
    public static void MapGetMeHistoryStatesEndpoint(this IEndpointRouteBuilder app)
    {
        app.MapGet("/me/statuses/history", async (
            [FromServices] IGetMeHistoryHandler handler,
            HttpContext httpContext,
            CancellationToken ct) =>
        {
            var result = await handler.HandleAsync(httpContext.User, ct);
            return result.ToApiResult();
        })
        .WithTags("Me")
        .Produces<GetHistoryStudentStatusesResponse>()
        .Produces<ProblemResponse>(StatusCodes.Status401Unauthorized)
        .Produces<ProblemResponse>(StatusCodes.Status404NotFound)
        .RequireAuthorization(AuthExtensions.Policies.StudentOnly);
    }
}
