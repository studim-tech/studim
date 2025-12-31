namespace Studim.Api.Features.Student.Update;

public static class UpdateStudentEndpoint
{
    public static void MapUpdateStudentEndpoint(this IEndpointRouteBuilder app)
    {
        app.MapPut("/{id:long}", async (
            long id,
            UpdateStudentRequest request,
            IUpdateStudentHandler handler,
            CancellationToken ct) =>
        {
            var response = await handler.Handle(id, request, ct);
            return response is null
                ? Results.NotFound()
                : Results.Ok(response);
        })
        .WithName("UpdateStudent")
        .WithTags("Students");
    }
}
