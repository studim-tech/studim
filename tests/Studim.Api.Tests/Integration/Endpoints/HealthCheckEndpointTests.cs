using System.Net;

namespace Studim.Api.Tests.Integration.Endpoints;

public class HealthCheckEndpointTests : IClassFixture<StudimApiFactory>
{
    private readonly HttpClient _client;

    public HealthCheckEndpointTests(StudimApiFactory factory)
    {
        _client = factory.CreateClient();
    }

    [Fact]
    public async Task HealthCheck_ShouldReturn200()
    {
        // Act
        var response = await _client.GetAsync("/health");

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.OK);
    }

    [Fact]
    public async Task HealthCheck_ShouldReturnHealthyContent()
    {
        // Act
        var response = await _client.GetAsync("/health");
        var content = await response.Content.ReadAsStringAsync();

        // Assert
        content.Should().Contain("Healthy");
    }
}
