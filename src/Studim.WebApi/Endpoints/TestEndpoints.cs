namespace Studim.WebApi.Endpoints;

public static class TestEndpoints
{
    public static void MapTestEndpoints(this IEndpointRouteBuilder app)
    {
        app.MapGet("/test", () => Results.Ok("Test endpoint is working!"))
            .WithTags("Test")
            .WithName("GetTest");
    }
}