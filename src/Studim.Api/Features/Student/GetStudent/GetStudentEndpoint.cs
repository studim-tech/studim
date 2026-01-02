using Microsoft.AspNetCore.Mvc;
using Studim.Api.Common.Result;

namespace Studim.Api.Features.Student.GetStudent;

public static class GetStudentEndpoint
{
    public static void MapGetStudentEndpoints(this IEndpointRouteBuilder app)
    {
        app.MapGet("/{id:long}", async (
            [FromRoute] long id,
            [FromServices] IGetStudentHandler handler,
            CancellationToken ct) =>
        {
            var response = await handler.HandleAsync(id, ct);
            return response.ToApiResult();
        })
        .Produces<GetStudentResponse>()
        .Produces<ProblemResponse>(StatusCodes.Status404NotFound);
    }
}
