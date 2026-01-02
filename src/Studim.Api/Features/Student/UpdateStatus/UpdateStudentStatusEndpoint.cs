using Studim.Api.Common.Result;

namespace Studim.Api.Features.Student.UpdateStatus;

public static class UpdateStudentStatusEndpoint
{
    public static void MapUpdateStatusEndpoint(this IEndpointRouteBuilder app)
    {
        app.MapPatch("/{id:long}/status", async (
            long id,
            UpdateStatusRequest request,
            IUpdateStatusHandler handler,
            CancellationToken ct) =>
        {
            var result = await handler.HandleAsync(id, request, ct);
            return result.ToApiResult();
        })
        .Produces<UpdateStatusResponse>()
        .Produces<ProblemResponse>(StatusCodes.Status400BadRequest)
        .Produces<ProblemResponse>(StatusCodes.Status404NotFound);
    }
}
