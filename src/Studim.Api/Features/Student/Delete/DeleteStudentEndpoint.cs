namespace Studim.Api.Features.Student.Delete;

public static class DeleteStudentEndpoint
{
    public static void MapDeleteStudentEndpoint(this IEndpointRouteBuilder app)
    {
        app.MapDelete("/{id:long}", async (
            long id, IDeleteStudentHandler handler, CancellationToken ct) =>
        {
            var result = await handler.Handle(id, ct);
            return result
                ? Results.NoContent()
                : Results.NotFound();
        })
        .WithName("DeleteStudent")
        .WithTags("Students");
    }
}
