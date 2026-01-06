using Microsoft.AspNetCore.Mvc;
using Studim.Api.Common.Result;
using Studim.Api.Features.Auth;

namespace Studim.Api.Features.Student.Status.GetHistory;

public static class GetHistoryEndpoint
{
    public static void MapGetHistoryStatesEndpoint(this IEndpointRouteBuilder app)
    {
        app.MapGet("/{studentId:long}/statuses/history", async (
            [FromRoute] long studentId,
            [FromServices] IGetHistoryHandler handler,
            CancellationToken ct) =>
        {
            var result = await handler.HandleAsync(studentId, ct);
            return result.ToApiResult();
        })
        .WithTags("Students")
        .Produces<GetHistoryStudentStatusesResponse>()
        .Produces<ProblemResponse>(StatusCodes.Status404NotFound)
        .RequireAuthorization(AuthExtensions.Policies.CuratorOnly);
    }
}
