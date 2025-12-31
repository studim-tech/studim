using System.Net;
using System.Net.Http.Json;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Studim.Api.Domain;
using Studim.Api.Features.Invitation.Create;
using Studim.Api.Infrastructure;

namespace Studim.Api.Tests.Integration.Endpoints;

public class InvitationEndpointsTests : IClassFixture<StudimApiFactory>, IAsyncLifetime
{
    private readonly StudimApiFactory _factory;
    private readonly HttpClient _client;

    public InvitationEndpointsTests(StudimApiFactory factory)
    {
        _factory = factory;
        _client = factory.CreateClient();
    }

    public async Task InitializeAsync()
    {
        await _factory.ResetDatabaseAsync();
    }

    public Task DisposeAsync() => Task.CompletedTask;

    #region POST /invitations

    [Fact]
    public async Task CreateInvitation_WithValidEmail_ShouldReturn201()
    {
        // Arrange
        var request = new CreateInvitationRequest("test@example.com");

        // Act
        var response = await _client.PostAsJsonAsync("/invitations", request);

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.Created);
        
        var result = await response.Content.ReadFromJsonAsync<CreateInvitationResponse>();
        result.Should().NotBeNull();
        result!.Email.Should().Be("test@example.com");
        result.Token.Should().NotBeNullOrEmpty();
        result.ExpiresAt.Should().BeAfter(DateTime.UtcNow);
    }

    [Fact]
    public async Task CreateInvitation_WithInvalidEmail_ShouldReturn400()
    {
        // Arrange
        var request = new CreateInvitationRequest("invalid-email");

        // Act
        var response = await _client.PostAsJsonAsync("/invitations", request);

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.BadRequest);
    }

    [Fact]
    public async Task CreateInvitation_WithEmptyEmail_ShouldReturn400()
    {
        // Arrange
        var request = new CreateInvitationRequest("");

        // Act
        var response = await _client.PostAsJsonAsync("/invitations", request);

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.BadRequest);
    }

    [Fact]
    public async Task CreateInvitation_WithExistingPendingInvitation_ShouldReturn409()
    {
        // Arrange
        using var scope = _factory.Services.CreateScope();
        var dbContext = scope.ServiceProvider.GetRequiredService<AppDbContext>();
        
        var existingInvitation = Invitation.Create("existing@example.com", "existing-token");
        dbContext.Invitations.Add(existingInvitation);
        await dbContext.SaveChangesAsync();

        var request = new CreateInvitationRequest("existing@example.com");

        // Act
        var response = await _client.PostAsJsonAsync("/invitations", request);

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.Conflict);
    }

    [Fact]
    public async Task CreateInvitation_WithExistingStudent_ShouldReturn409()
    {
        // Arrange
        using var scope = _factory.Services.CreateScope();
        var dbContext = scope.ServiceProvider.GetRequiredService<AppDbContext>();
        
        var invitation = Invitation.Create("student@example.com", "token");
        invitation.Complete();
        dbContext.Invitations.Add(invitation);
        await dbContext.SaveChangesAsync();

        var student = Student.CreateFromInvitation("student@example.com", "John", "Doe", invitation.Id);
        dbContext.Students.Add(student);
        await dbContext.SaveChangesAsync();

        var request = new CreateInvitationRequest("student@example.com");

        // Act
        var response = await _client.PostAsJsonAsync("/invitations", request);

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.Conflict);
    }

    [Fact]
    public async Task CreateInvitation_ShouldNormalizeEmailToLowerCase()
    {
        // Arrange
        var request = new CreateInvitationRequest("TEST@EXAMPLE.COM");

        // Act
        var response = await _client.PostAsJsonAsync("/invitations", request);

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.Created);
        
        var result = await response.Content.ReadFromJsonAsync<CreateInvitationResponse>();
        result!.Email.Should().Be("test@example.com");
    }

    #endregion
}
