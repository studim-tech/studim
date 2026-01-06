using Microsoft.AspNetCore.Mvc;
using Studim.Api.Common.Result;
using Studim.Api.Features.Auth;

namespace Studim.Api.Features.Enrollment.Status.Update;

public static class UpdateStatusEndpoint
{
    public static void MapUpdateStatusEndpoint(this IEndpointRouteBuilder app)
    {
        app.MapPut("/{id:long}/status", async (
            [FromRoute] long id,
            [FromBody] UpdateEnrollmentStatusRequest request,
            [FromServices] IUpdateStatusHandler handler,
            CancellationToken ct) =>
        {
            var result = await handler.HandleAsync(id, request, ct);
            return result.ToApiResult();
        })
        .WithTags("Enrollments")
        .Produces<UpdateEnrollmentStatusResponse>()
        .Produces<ProblemResponse>(StatusCodes.Status400BadRequest)
        .Produces<ProblemResponse>(StatusCodes.Status404NotFound)
        .RequireAuthorization(AuthExtensions.Policies.CuratorOnly);
    }
}
