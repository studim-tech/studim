using Microsoft.AspNetCore.Mvc;
using Studim.Api.Common.Result;

namespace Studim.Api.Features.Student.GetStatus;

public static class GetStudentStatusEndpoint
{
    public static void MapGetStatusHistoryEndpoint(this IEndpointRouteBuilder app)
    {
        app.MapGet("/{id:long}/statuses/history", async (
            [FromRoute] long id,
            [FromServices] IGetStatusHandler handler,
            CancellationToken ct) =>
        {
            var result = await handler.HandleHistoryStatusesAsync(id, ct);
            return result.ToApiResult();
        })
        .Produces<HistoryStatusesResponse>()
        .ProducesProblem(StatusCodes.Status404NotFound);
        
        app.MapGet("/{id:long}/statuses/next", async (
            [FromRoute] long id,
            [FromServices] IGetStatusHandler handler,
            CancellationToken ct) =>
        {
            var result = await handler.HandleAvailableStatusesAsync(id, ct);
            return result.ToApiResult();
        })
        .Produces<AvailableStatusesResponse>()
        .ProducesProblem(StatusCodes.Status404NotFound);
    }
}
