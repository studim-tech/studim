using Microsoft.AspNetCore.Mvc;
using Studim.Api.Common.Result;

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
        .Produces<GetNextResponse>()
        .Produces<ProblemResponse>(StatusCodes.Status404NotFound);
    }
}
