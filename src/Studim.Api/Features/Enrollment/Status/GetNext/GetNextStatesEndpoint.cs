using Microsoft.AspNetCore.Mvc;
using Studim.Api.Common.Result;
using Studim.Api.Features.Auth;

namespace Studim.Api.Features.Enrollment.Status.GetNext;

public static class GetNextStatesEndpoint
{
    public static void MapGetNextStatesEndpoint(this IEndpointRouteBuilder app)
    {
        app.MapGet("/{enrollmentId:long}/statuses/next", async (
            [FromRoute] long enrollmentId,
            [FromServices] IGetNextStatesHandler handler,
            CancellationToken ct) =>
        {
            var result = await handler.HandleAsync(enrollmentId, ct);
            return result.ToApiResult();
        })
        .WithTags("Enrollments")
        .Produces<GetNextEnrollmentStatusesResponse>()
        .Produces<ProblemResponse>(StatusCodes.Status404NotFound)
        .RequireAuthorization(AuthExtensions.Policies.CuratorOnly);
    }
}
