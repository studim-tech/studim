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
        .WithName("GetStudentStatus")
        .WithTags("Students")
        .WithSummary("Get current student status")
        .WithDescription("Returns the current status of a student.")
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
        .WithName("GetStudentNextStatuses")
        .WithTags("Students")
        .WithSummary("Get available next statuses for student")
        .WithDescription("Returns the list of valid next statuses for a student based on their current status.")
        .Produces<AvailableStatusesResponse>()
        .ProducesProblem(StatusCodes.Status404NotFound);
    }
}
