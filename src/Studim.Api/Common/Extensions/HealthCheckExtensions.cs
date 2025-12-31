namespace Studim.Api.Common.Extensions;

public static class HealthCheckExtensions
{
    public static IEndpointRouteBuilder MapHealthCheckEndpoint(this IEndpointRouteBuilder app)
    {
        app.MapGet("/health", () => Results.Ok(new HealthCheckResponse(
            Status: "Healthy",
            Timestamp: DateTime.UtcNow,
            Service: "Studim API")))
            .WithName("HealthCheck")
            .WithTags("Health")
            .WithDescription("Returns the health status of the API");

        return app;
    }
}

public sealed record HealthCheckResponse(
    string Status,
    DateTime Timestamp,
    string Service);
