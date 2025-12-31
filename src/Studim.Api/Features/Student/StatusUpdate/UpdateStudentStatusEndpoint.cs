using FluentValidation;
using Studim.Api.Common;
using Studim.Api.Common.Result;

namespace Studim.Api.Features.Student.StatusUpdate;

public static class UpdateStudentStatusEndpoint
{
    public static void MapUpdateStatusEndpoint(this IEndpointRouteBuilder app)
    {
        app.MapPatch("/{id:long}/status", async (
            long id,
            UpdateStatusRequest request,
            IValidator<UpdateStatusRequest> validator,
            IUpdateStatusHandler handler,
            CancellationToken ct) =>
        {
            var result = await handler.HandleAsync(id, request, ct);
            return result.ToApiResult();
        })
        .WithName("UpdateStudentStatus")
        .WithTags("Students")
        .WithSummary("Update student status (legalization workflow)")
        .WithDescription("Transitions student to a new status. Valid transitions: Application → Relocation → Legalization → Archived. Can also archive from any non-archived status.")
        .Produces<UpdateStatusResponse>()
        .Produces<ProblemResponse>(StatusCodes.Status400BadRequest)
        .Produces<ProblemResponse>(StatusCodes.Status404NotFound);
    }
}
