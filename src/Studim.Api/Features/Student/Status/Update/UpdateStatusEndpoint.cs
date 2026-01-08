using Microsoft.AspNetCore.Mvc;
using Studim.Api.Common.Result;
using Studim.Api.Features.Auth;

namespace Studim.Api.Features.Student.Status.Update;

public static class UpdateStatusEndpoint
{
    public static void MapUpdateStatusEndpoint(this IEndpointRouteBuilder app)
    {
        app.MapPatch("/{studentId:long}/statuses", async (
            [FromRoute] long studentId,
            [FromBody] StudentStatusUpdateRequest request,
            [FromServices] IUpdateStatusHandler handler,
            CancellationToken ct) =>
        {
            var result = await handler.HandleAsync(studentId, request, ct);
            return result.ToApiResult();
        })
        .WithTags("Students")
        .Produces<StudentStatusUpdateResponse>()
        .Produces<ProblemResponse>(StatusCodes.Status400BadRequest)
        .Produces<ProblemResponse>(StatusCodes.Status404NotFound)
        .RequireAuthorization(AuthExtensions.Policies.CuratorOnly);
    }
}
