using System.Net;
using System.Net.Http.Json;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Studim.Api.Domain;
using Studim.Api.Features.Student.Create;
using Studim.Api.Features.Student.Get;
using Studim.Api.Features.Student.Update;
using Studim.Api.Infrastructure;

namespace Studim.Api.Tests.Integration.Endpoints;

public class StudentEndpointsTests : IClassFixture<StudimApiFactory>, IAsyncLifetime
{
    private readonly StudimApiFactory _factory;
    private readonly HttpClient _client;

    public StudentEndpointsTests(StudimApiFactory factory)
    {
        _factory = factory;
        _client = factory.CreateClient();
    }

    public async Task InitializeAsync()
    {
        await _factory.ResetDatabaseAsync();
    }

    public Task DisposeAsync() => Task.CompletedTask;

    #region POST /students/{token}

    [Fact]
    public async Task CreateStudent_WithValidToken_ShouldReturn201()
    {
        // Arrange
        var token = await CreatePendingInvitationAsync("test@example.com");
        var request = new CreateStudentRequest("test@example.com", "John", "Doe");

        // Act
        var response = await _client.PostAsJsonAsync($"/students/{token}", request);

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.Created);
        
        var result = await response.Content.ReadFromJsonAsync<CreateStudentResponse>();
        result.Should().NotBeNull();
        result!.Email.Should().Be("test@example.com");
        result.FirstName.Should().Be("John");
        result.LastName.Should().Be("Doe");
    }

    [Fact]
    public async Task CreateStudent_WithInvalidToken_ShouldReturn404()
    {
        // Arrange
        var request = new CreateStudentRequest("test@example.com", "John", "Doe");

        // Act
        var response = await _client.PostAsJsonAsync("/students/invalid-token", request);

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.NotFound);
    }

    [Fact]
    public async Task CreateStudent_WithExpiredToken_ShouldReturn400()
    {
        // Arrange
        var token = await CreateExpiredInvitationAsync("test@example.com");
        var request = new CreateStudentRequest("test@example.com", "John", "Doe");

        // Act
        var response = await _client.PostAsJsonAsync($"/students/{token}", request);

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.BadRequest);
    }

    [Fact]
    public async Task CreateStudent_WithAlreadyUsedToken_ShouldReturn400()
    {
        // Arrange
        var token = await CreateCompletedInvitationAsync("test@example.com");
        var request = new CreateStudentRequest("test@example.com", "John", "Doe");

        // Act
        var response = await _client.PostAsJsonAsync($"/students/{token}", request);

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.BadRequest);
    }

    [Fact]
    public async Task CreateStudent_WithEmptyFirstName_ShouldReturn400()
    {
        // Arrange
        var token = await CreatePendingInvitationAsync("test@example.com");
        var request = new CreateStudentRequest("test@example.com", "", "Doe");

        // Act
        var response = await _client.PostAsJsonAsync($"/students/{token}", request);

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.BadRequest);
    }

    [Fact]
    public async Task CreateStudent_ShouldMarkInvitationAsCompleted()
    {
        // Arrange
        var token = await CreatePendingInvitationAsync("test@example.com");
        var request = new CreateStudentRequest("test@example.com", "John", "Doe");

        // Act
        await _client.PostAsJsonAsync($"/students/{token}", request);

        // Assert
        using var scope = _factory.Services.CreateScope();
        var dbContext = scope.ServiceProvider.GetRequiredService<AppDbContext>();
        var invitation = await dbContext.Invitations.FirstAsync(i => i.Token == token);
        invitation.Status.Should().Be(InvitationStatus.Completed);
    }

    #endregion

    #region GET /students

    [Fact]
    public async Task GetAllStudents_WithNoStudents_ShouldReturnEmptyList()
    {
        // Act
        var response = await _client.GetAsync("/students");

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.OK);
        
        var result = await response.Content.ReadFromJsonAsync<GetAllStudentsResponse>();
        result!.Students.Should().BeEmpty();
    }

    [Fact]
    public async Task GetAllStudents_WithStudents_ShouldReturnAllStudents()
    {
        // Arrange
        await CreateStudentAsync("john@example.com", "John", "Doe");
        await CreateStudentAsync("jane@example.com", "Jane", "Smith");

        // Act
        var response = await _client.GetAsync("/students");

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.OK);
        
        var result = await response.Content.ReadFromJsonAsync<GetAllStudentsResponse>();
        result!.Students.Should().HaveCount(2);
    }

    [Fact]
    public async Task GetAllStudents_ShouldNotReturnDeletedStudents()
    {
        // Arrange
        var studentId = await CreateStudentAsync("john@example.com", "John", "Doe");
        await SoftDeleteStudentAsync(studentId);
        await CreateStudentAsync("jane@example.com", "Jane", "Smith");

        // Act
        var response = await _client.GetAsync("/students");

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.OK);
        
        var result = await response.Content.ReadFromJsonAsync<GetAllStudentsResponse>();
        result!.Students.Should().HaveCount(1);
        result.Students.First().Email.Should().Be("jane@example.com");
    }

    #endregion

    #region GET /students/{id}

    [Fact]
    public async Task GetStudentById_WithExistingStudent_ShouldReturn200()
    {
        // Arrange
        var studentId = await CreateStudentAsync("test@example.com", "John", "Doe");

        // Act
        var response = await _client.GetAsync($"/students/{studentId}");

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.OK);
        
        var result = await response.Content.ReadFromJsonAsync<GetStudentResponse>();
        result!.Email.Should().Be("test@example.com");
        result.FirstName.Should().Be("John");
        result.LastName.Should().Be("Doe");
    }

    [Fact]
    public async Task GetStudentById_WithNonExistentStudent_ShouldReturn404()
    {
        // Act
        var response = await _client.GetAsync("/students/999");

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.NotFound);
    }

    [Fact]
    public async Task GetStudentById_WithDeletedStudent_ShouldReturn404()
    {
        // Arrange
        var studentId = await CreateStudentAsync("test@example.com", "John", "Doe");
        await SoftDeleteStudentAsync(studentId);

        // Act
        var response = await _client.GetAsync($"/students/{studentId}");

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.NotFound);
    }

    #endregion

    #region PUT /students/{id}

    [Fact]
    public async Task UpdateStudent_WithExistingStudent_ShouldReturn200()
    {
        // Arrange
        var studentId = await CreateStudentAsync("test@example.com", "John", "Doe");
        var request = new UpdateStudentRequest("Jane", "Smith");

        // Act
        var response = await _client.PutAsJsonAsync($"/students/{studentId}", request);

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.OK);
        
        var result = await response.Content.ReadFromJsonAsync<UpdateStudentResponse>();
        result!.FirstName.Should().Be("Jane");
        result.LastName.Should().Be("Smith");
        result.Email.Should().Be("test@example.com"); // Email should not change
    }

    [Fact]
    public async Task UpdateStudent_WithNonExistentStudent_ShouldReturn404()
    {
        // Arrange
        var request = new UpdateStudentRequest("Jane", "Smith");

        // Act
        var response = await _client.PutAsJsonAsync("/students/999", request);

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.NotFound);
    }

    [Fact]
    public async Task UpdateStudent_WithEmptyFirstName_ShouldReturn400()
    {
        // Arrange
        var studentId = await CreateStudentAsync("test@example.com", "John", "Doe");
        var request = new UpdateStudentRequest("", "Smith");

        // Act
        var response = await _client.PutAsJsonAsync($"/students/{studentId}", request);

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.BadRequest);
    }

    [Fact]
    public async Task UpdateStudent_ShouldPersistChanges()
    {
        // Arrange
        var studentId = await CreateStudentAsync("test@example.com", "John", "Doe");
        var request = new UpdateStudentRequest("Jane", "Smith");

        // Act
        await _client.PutAsJsonAsync($"/students/{studentId}", request);

        // Assert - Verify by getting the student
        var getResponse = await _client.GetAsync($"/students/{studentId}");
        var result = await getResponse.Content.ReadFromJsonAsync<GetStudentResponse>();
        result!.FirstName.Should().Be("Jane");
        result.LastName.Should().Be("Smith");
    }

    #endregion

    #region DELETE /students/{id}

    [Fact]
    public async Task DeleteStudent_WithExistingStudent_ShouldReturn204()
    {
        // Arrange
        var studentId = await CreateStudentAsync("test@example.com", "John", "Doe");

        // Act
        var response = await _client.DeleteAsync($"/students/{studentId}");

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.NoContent);
    }

    [Fact]
    public async Task DeleteStudent_WithNonExistentStudent_ShouldReturn404()
    {
        // Act
        var response = await _client.DeleteAsync("/students/999");

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.NotFound);
    }

    [Fact]
    public async Task DeleteStudent_ShouldSoftDelete()
    {
        // Arrange
        var studentId = await CreateStudentAsync("test@example.com", "John", "Doe");

        // Act
        await _client.DeleteAsync($"/students/{studentId}");

        // Assert - Student should not be found via API
        var getResponse = await _client.GetAsync($"/students/{studentId}");
        getResponse.StatusCode.Should().Be(HttpStatusCode.NotFound);

        // But should still exist in database
        using var scope = _factory.Services.CreateScope();
        var dbContext = scope.ServiceProvider.GetRequiredService<AppDbContext>();
        var student = await dbContext.Students
            .IgnoreQueryFilters()
            .FirstOrDefaultAsync(s => s.Id == studentId);
        student.Should().NotBeNull();
        student!.DeletedAt.Should().NotBeNull();
    }

    #endregion

    #region Helper Methods

    private async Task<string> CreatePendingInvitationAsync(string email)
    {
        using var scope = _factory.Services.CreateScope();
        var dbContext = scope.ServiceProvider.GetRequiredService<AppDbContext>();
        
        var token = Guid.NewGuid().ToString("N");
        var invitation = Invitation.Create(email, token);
        dbContext.Invitations.Add(invitation);
        await dbContext.SaveChangesAsync();
        
        return token;
    }

    private async Task<string> CreateExpiredInvitationAsync(string email)
    {
        using var scope = _factory.Services.CreateScope();
        var dbContext = scope.ServiceProvider.GetRequiredService<AppDbContext>();
        
        var token = Guid.NewGuid().ToString("N");
        var invitation = Invitation.Create(email, token, -1); // Expired
        dbContext.Invitations.Add(invitation);
        await dbContext.SaveChangesAsync();
        
        return token;
    }

    private async Task<string> CreateCompletedInvitationAsync(string email)
    {
        using var scope = _factory.Services.CreateScope();
        var dbContext = scope.ServiceProvider.GetRequiredService<AppDbContext>();
        
        var token = Guid.NewGuid().ToString("N");
        var invitation = Invitation.Create(email, token);
        invitation.Complete();
        dbContext.Invitations.Add(invitation);
        await dbContext.SaveChangesAsync();
        
        return token;
    }

    private async Task<long> CreateStudentAsync(string email, string firstName, string lastName)
    {
        using var scope = _factory.Services.CreateScope();
        var dbContext = scope.ServiceProvider.GetRequiredService<AppDbContext>();
        
        // Create invitation first
        var token = Guid.NewGuid().ToString("N");
        var invitation = Invitation.Create(email, token);
        invitation.Complete();
        dbContext.Invitations.Add(invitation);
        await dbContext.SaveChangesAsync();

        // Create student
        var student = Student.CreateFromInvitation(email, firstName, lastName, invitation.Id);
        dbContext.Students.Add(student);
        await dbContext.SaveChangesAsync();
        
        return student.Id;
    }

    private async Task SoftDeleteStudentAsync(long studentId)
    {
        using var scope = _factory.Services.CreateScope();
        var dbContext = scope.ServiceProvider.GetRequiredService<AppDbContext>();
        
        var student = await dbContext.Students.FindAsync(studentId);
        student!.Delete();
        await dbContext.SaveChangesAsync();
    }

    #endregion
}
