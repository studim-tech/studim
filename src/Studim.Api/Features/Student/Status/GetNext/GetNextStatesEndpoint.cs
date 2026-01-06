using Microsoft.AspNetCore.Mvc;
using Studim.Api.Common.Result;
using Studim.Api.Features.Auth;

namespace Studim.Api.Features.Student.Status.GetNext;

public static class GetNextStatesEndpoint
{
    public static void MapGetNextStatesEndpoint(this IEndpointRouteBuilder app)
    {
        app.MapGet("/{studentId:long}/statuses/next", async (
            [FromRoute] long studentId,
            [FromServices] IGetNextStatesHandler handler,
            CancellationToken ct) =>
        {
            var result = await handler.HandleAsync(studentId, ct);
            return result.ToApiResult();
        })
        .WithTags("Students")
        .Produces<GetNextStudentStatusesResponse>()
        .Produces<ProblemResponse>(StatusCodes.Status404NotFound)
        .RequireAuthorization(AuthExtensions.Policies.CuratorOnly);
    }
}
