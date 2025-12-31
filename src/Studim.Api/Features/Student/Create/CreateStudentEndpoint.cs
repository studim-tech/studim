namespace Studim.Api.Features.Student.Create;

public static class CreateStudentEndpoint
{
    public static void MapCreateStudentEndpoint(this IEndpointRouteBuilder app)
    {
        app.MapPost("/", async (
            CreateStudentRequest request, 
            ICreateStudentHandler handler, 
            CancellationToken ct) =>
        {
            var response = await handler.Handle(request, ct);
            return response is null
                ? Results.BadRequest()
                : Results.Created($"/students/{response.Id}", response);
        })
        .WithName("CreateStudent")
        .WithTags("Students");
    }
}