using System.Net;
using System.Net.Http.Json;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Studim.Api.Common.Pagination;
using Studim.Api.Domain;
using Studim.Api.Features.Student.Create;
using Studim.Api.Features.Student.Get;
using Studim.Api.Features.Student.GetStatus;
using Studim.Api.Features.Student.Update;
using Studim.Api.Features.Student.UpdateStatus;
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
        result.Pagination.Total.Should().Be(0);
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
        result.Pagination.Total.Should().Be(2);
    }

    [Fact]
    public async Task GetAllStudents_WithPagination_ShouldReturnCorrectPage()
    {
        // Arrange
        for (int i = 1; i <= 15; i++)
        {
            await CreateStudentAsync($"student{i}@example.com", $"First{i}", $"Last{i}");
        }

        // Act
        var response = await _client.GetAsync("/students?page=2&limit=5");

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.OK);
        
        var result = await response.Content.ReadFromJsonAsync<GetAllStudentsResponse>();
        result!.Students.Should().HaveCount(5);
        result.Pagination.Page.Should().Be(2);
        result.Pagination.Limit.Should().Be(5);
        result.Pagination.Total.Should().Be(15);
        result.Pagination.TotalPages.Should().Be(3);
    }

    [Fact]
    public async Task GetAllStudents_WithSorting_ShouldReturnSortedResults()
    {
        // Arrange
        await CreateStudentAsync("z@example.com", "Zack", "Alpha");
        await CreateStudentAsync("a@example.com", "Alice", "Zeta");

        // Act
        var response = await _client.GetAsync("/students?orderBy=lastName:asc");

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.OK);
        
        var result = await response.Content.ReadFromJsonAsync<GetAllStudentsResponse>();
        result!.Students.Should().HaveCount(2);
        result.Students.First().LastName.Should().Be("Alpha");
        result.Students.Last().LastName.Should().Be("Zeta");
    }

    [Fact]
    public async Task GetAllStudents_WithMultipleSorting_ShouldApplyAllSorts()
    {
        // Arrange
        await CreateStudentAsync("a@example.com", "Alice", "Smith");
        await CreateStudentAsync("b@example.com", "Bob", "Smith");
        await CreateStudentAsync("c@example.com", "Charlie", "Doe");

        // Act
        var response = await _client.GetAsync("/students?orderBy=lastName:asc,firstName:desc");

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.OK);
        
        var result = await response.Content.ReadFromJsonAsync<GetAllStudentsResponse>();
        result!.Students.Should().HaveCount(3);
        result.Students[0].LastName.Should().Be("Doe");
        result.Students[1].FirstName.Should().Be("Bob"); // Smith, Bob before Alice (desc)
        result.Students[2].FirstName.Should().Be("Alice");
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

    #region PATCH /students/{id}/status

    [Fact]
    public async Task UpdateStatus_WithValidTransition_ShouldReturn200()
    {
        // Arrange
        var studentId = await CreateStudentAsync("test@example.com", "John", "Doe");
        var request = new UpdateStatusRequest(StudentStatus.Relocation);

        // Act
        var response = await _client.PatchAsJsonAsync($"/students/{studentId}/status", request);

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.OK);
        
        var result = await response.Content.ReadFromJsonAsync<UpdateStatusResponse>();
        result!.PreviousStatus.Should().Be(StudentStatus.Application);
        result.CurrentStatus.Should().Be(StudentStatus.Relocation);
        result.AllowedNextStatuses.Should().Contain(StudentStatus.Legalization);
        result.AllowedNextStatuses.Should().Contain(StudentStatus.Archived);
    }

    [Fact]
    public async Task UpdateStatus_WithInvalidTransition_ShouldReturn400()
    {
        // Arrange
        var studentId = await CreateStudentAsync("test@example.com", "John", "Doe");
        var request = new UpdateStatusRequest(StudentStatus.Legalization); // Can't skip Relocation

        // Act
        var response = await _client.PatchAsJsonAsync($"/students/{studentId}/status", request);

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.BadRequest);
    }

    [Fact]
    public async Task UpdateStatus_WithNonExistentStudent_ShouldReturn404()
    {
        // Arrange
        var request = new UpdateStatusRequest(StudentStatus.Relocation);

        // Act
        var response = await _client.PatchAsJsonAsync("/students/999/status", request);

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.NotFound);
    }

    [Fact]
    public async Task UpdateStatus_ShouldCreateHistoryRecord()
    {
        // Arrange
        var studentId = await CreateStudentAsync("test@example.com", "John", "Doe");
        var request = new UpdateStatusRequest(StudentStatus.Relocation, "Moving to relocation");

        // Act
        await _client.PatchAsJsonAsync($"/students/{studentId}/status", request);

        // Assert
        using var scope = _factory.Services.CreateScope();
        var dbContext = scope.ServiceProvider.GetRequiredService<AppDbContext>();
        var history = await dbContext.StudentStatusHistory
            .FirstOrDefaultAsync(h => h.StudentId == studentId);
        
        history.Should().NotBeNull();
        history!.FromStatus.Should().Be(StudentStatus.Application);
        history.ToStatus.Should().Be(StudentStatus.Relocation);
        history.Comment.Should().Be("Moving to relocation");
    }

    [Fact]
    public async Task UpdateStatus_MultipleTransitions_ShouldTrackAllHistory()
    {
        // Arrange
        var studentId = await CreateStudentAsync("test@example.com", "John", "Doe");

        // Act - Transition through all statuses
        await _client.PatchAsJsonAsync($"/students/{studentId}/status", 
            new UpdateStatusRequest(StudentStatus.Relocation, "Step 1"));
        await _client.PatchAsJsonAsync($"/students/{studentId}/status", 
            new UpdateStatusRequest(StudentStatus.Legalization, "Step 2"));
        await _client.PatchAsJsonAsync($"/students/{studentId}/status", 
            new UpdateStatusRequest(StudentStatus.Archived, "Step 3"));

        // Assert
        using var scope = _factory.Services.CreateScope();
        var dbContext = scope.ServiceProvider.GetRequiredService<AppDbContext>();
        var historyCount = await dbContext.StudentStatusHistory
            .Where(h => h.StudentId == studentId)
            .CountAsync();
        
        historyCount.Should().Be(3);
    }

    #endregion

    #region GET /students/{id}/status/history

    [Fact]
    public async Task GetStatusHistory_WithExistingStudent_ShouldReturn200()
    {
        // Arrange
        var studentId = await CreateStudentAsync("test@example.com", "John", "Doe");
        await _client.PatchAsJsonAsync($"/students/{studentId}/status", 
            new UpdateStatusRequest(StudentStatus.Relocation, "First transition"));

        // Act
        var response = await _client.GetAsync($"/students/{studentId}/status/history");

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.OK);
        
        var result = await response.Content.ReadFromJsonAsync<HistoryStatusesResponse>();
        result.StatusHistories.Should().HaveCount(1);
        result!.StatusHistories[0].FromStatus.Should().Be(StudentStatus.Application);
        result.StatusHistories[0].ToStatus.Should().Be(StudentStatus.Relocation);
        result.StatusHistories[0].Comment.Should().Be("First transition");
    }

    [Fact]
    public async Task GetStatusHistory_WithNoHistory_ShouldReturnEmptyList()
    {
        // Arrange
        var studentId = await CreateStudentAsync("test@example.com", "John", "Doe");

        // Act
        var response = await _client.GetAsync($"/students/{studentId}/status/history");

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.OK);
        
        var result = await response.Content.ReadFromJsonAsync<HistoryStatusesResponse>();
        result.StatusHistories.Should().BeEmpty();
    }

    [Fact]
    public async Task GetStatusHistory_WithNonExistentStudent_ShouldReturn404()
    {
        // Act
        var response = await _client.GetAsync("/students/999/status/history");

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.NotFound);
    }

    [Fact]
    public async Task GetStatusHistory_ShouldReturnOrderedByMostRecentFirst()
    {
        // Arrange
        var studentId = await CreateStudentAsync("test@example.com", "John", "Doe");
        
        await _client.PatchAsJsonAsync($"/students/{studentId}/status", 
            new UpdateStatusRequest(StudentStatus.Relocation, "First"));
        await Task.Delay(10);
        await _client.PatchAsJsonAsync($"/students/{studentId}/status", 
            new UpdateStatusRequest(StudentStatus.Legalization, "Second"));

        // Act
        var response = await _client.GetAsync($"/students/{studentId}/status/history");

        // Assert
        var result = await response.Content.ReadFromJsonAsync<HistoryStatusesResponse>();
        result.StatusHistories.Should().HaveCount(2);
        result!.StatusHistories[0].ToStatus.Should().Be(StudentStatus.Legalization); // Most recent first
        result.StatusHistories[1].ToStatus.Should().Be(StudentStatus.Relocation);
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

    #endregion
}
