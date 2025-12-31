using Studim.Api.Common.Result;

namespace Studim.Api.Features.Student.StatusGet;

public static class GetStudentStatusHistoryEndpoint
{
    public static void MapGetStatusHistoryEndpoint(this IEndpointRouteBuilder app)
    {
        app.MapGet("/{id:long}/status/history", async (
            long id,
            IGetStatusHistoryHandler handler,
            CancellationToken ct) =>
        {
            var result = await handler.HandleAsync(id, ct);
            return result.ToApiResult();
        })
        .WithName("GetStudentStatusHistory")
        .WithTags("Students")
        .WithSummary("Get student status change history")
        .WithDescription("Returns all status transitions for a student, ordered by most recent first.")
        .Produces<IReadOnlyList<StatusHistoryResponse>>()
        .ProducesProblem(StatusCodes.Status404NotFound);
    }
}
