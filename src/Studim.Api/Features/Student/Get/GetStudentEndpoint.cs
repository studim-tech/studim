namespace Studim.Api.Features.Student.Get;

public static class GetStudentEndpoint
{
    public static void MapGetStudentEndpoints(this IEndpointRouteBuilder app)
    {
        app.MapGet("/", async (
            IGetStudentHandler handler,
            CancellationToken ct) =>
        {
            var response = await handler.GetAll(ct);
            return Results.Ok(response);
        })
        .WithName("GetAllStudents")
        .WithTags("Students");

        app.MapGet("/{id:long}", async (
            long id,
            IGetStudentHandler handler,
            CancellationToken ct) =>
        {
            var response = await handler.GetById(id, ct);
            return response is null
                ? Results.NotFound()
                : Results.Ok(response);
        })
        .WithName("GetStudentById")
        .WithTags("Students");
    }
}
