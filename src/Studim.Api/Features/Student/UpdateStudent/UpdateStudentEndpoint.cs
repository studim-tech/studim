using Microsoft.AspNetCore.Mvc;
using Studim.Api.Common.Result;

namespace Studim.Api.Features.Student.UpdateStudent;

public static class UpdateStudentEndpoint
{
    public static void MapUpdateStudentEndpoint(this IEndpointRouteBuilder app)
    {
        app.MapPut("/{id:long}", async (
            [FromRoute] long id,
            [FromBody] UpdateStudentRequest request,
            [FromServices] IUpdateStudentHandler handler,
            CancellationToken ct) =>
        {
            var result = await handler.HandleAsync(id, request, ct);
            return result.ToApiResult();
        })
        .Produces<UpdateStudentResponse>()
        .Produces<ProblemResponse>(StatusCodes.Status404NotFound);
    }
}
