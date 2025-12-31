using Studim.Api.Common;

namespace Studim.Api.Features.Student.Delete;

public static class DeleteStudentEndpoint
{
    public static void MapDeleteStudentEndpoint(this IEndpointRouteBuilder app)
    {
        app.MapDelete("/{id:long}", async (
            long id, IDeleteStudentHandler handler, CancellationToken ct) =>
        {
            var result = await handler.Handle(id, ct);
            return result.ToApiResult();
        })
        .WithName("DeleteStudent")
        .WithTags("Students")
        .Produces(StatusCodes.Status204NoContent)
        .Produces<ProblemResponse>(StatusCodes.Status404NotFound);
    }
}
