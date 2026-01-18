using Microsoft.AspNetCore.Mvc;
using Studim.Api.Common.Result;
using Studim.Api.Features.Auth;

namespace Studim.Api.Features.Student.Update;

public static class UpdateEndpoint
{
    public static void MapUpdateEndpoint(this IEndpointRouteBuilder app)
    {
        app.MapPut("/{studentId:long}", async (
            [FromRoute] long studentId,
            [FromBody] StudentUpdateRequest request,
            [FromServices] IUpdateHandler handler,
            CancellationToken ct) =>
        {
            var result = await handler.HandleAsync(studentId, request, ct);
            return result.ToApiResult();
        })
        .WithTags("Students")
        .Produces<StudentResponse>()
        .Produces<ProblemResponse>(StatusCodes.Status404NotFound)
        .RequireAuthorization(AuthExtensions.Policies.CuratorOnly);
    }
}
