using Studim.Api.Common.Result;

namespace Studim.Api.Features.Student.GetStatus;

public static class GetStudentStatusEndpoint
{
    public static void MapGetStatusHistoryEndpoint(this IEndpointRouteBuilder app)
    {
        app.MapGet("/{id:long}/status/history", async (
            long id,
            IGetStatusHandler handler,
            CancellationToken ct) =>
        {
            var result = await handler.HandleHistoryStatusesAsync(id, ct);
            return result.ToApiResult();
        })
        .Produces<HistoryStatusesResponse>()
        .ProducesProblem(StatusCodes.Status404NotFound);
        
        app.MapGet("/{id:long}/status/next", async (
            long id,
            IGetStatusHandler handler,
            CancellationToken ct) =>
        {
            var result = await handler.HandleAvailableStatusesAsync(id, ct);
            return result.ToApiResult();
        })
        .Produces<AvailableStatusesResponse>()
        .ProducesProblem(StatusCodes.Status404NotFound);
    }
}
