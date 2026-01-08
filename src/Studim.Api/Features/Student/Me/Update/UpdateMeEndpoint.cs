using Microsoft.AspNetCore.Mvc;
using Studim.Api.Common.Result;

namespace Studim.Api.Features.Student.Me.Update;

public static class UpdateMeEndpoint
{
    public static void MapUpdateMeEndpoint(this IEndpointRouteBuilder app)
    {
        app.MapPut("/me", async (
            [FromServices] IUpdateMeHandler handler,
            [FromBody] StudentUpdateRequest request,
            HttpContext httpContext,
            CancellationToken ct) =>
        {
            var result = await handler.HandleAsync(httpContext.User, request, ct);
            return result.ToApiResult();
        })
        .WithTags("Me")
        .Produces<StudentResponse>()
        .Produces<ProblemResponse>(StatusCodes.Status400BadRequest)
        .RequireAuthorization();
    }
}