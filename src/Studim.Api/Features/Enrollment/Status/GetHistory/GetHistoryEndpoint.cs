using Microsoft.AspNetCore.Mvc;
using Studim.Api.Common.Result;
using Studim.Api.Features.Auth;

namespace Studim.Api.Features.Enrollment.Status.GetHistory;

public static class GetHistoryEndpoint
{
    public static void MapGetHistoryStatesEndpoint(this IEndpointRouteBuilder app)
    {
        app.MapGet("/{enrollmentId:long}/statuses/history", async (
            [FromRoute] long enrollmentId,
            [FromServices] IGetHistoryHandler handler,
            CancellationToken ct) =>
        {
            var result = await handler.HandleAsync(enrollmentId, ct);
            return result.ToApiResult();
        })
        .WithTags("Enrollments")
        .Produces<GetHistoryEnrollmentStatusesResponse>()
        .Produces<ProblemResponse>(StatusCodes.Status404NotFound)
        .RequireAuthorization(AuthExtensions.Policies.CuratorOnly);
    }
}
