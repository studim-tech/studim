using System.Net;
using System.Net.Http.Json;
using Microsoft.Extensions.DependencyInjection;
using Studim.Api.Common.Pagination;
using Studim.Api.Domain;
using Studim.Api.Features.Document.CreateRequirement;
using Studim.Api.Features.Document.CreateType;
using Studim.Api.Features.Document.GetAllRequirements;
using Studim.Api.Features.Document.GetAllTypes;
using Studim.Api.Features.Document.GetRequirement;
using Studim.Api.Features.Document.GetType;
using Studim.Api.Features.Document.UpdateRequirement;
using Studim.Api.Features.Document.UpdateState;
using Studim.Api.Features.Document.UpdateType;
using Studim.Api.Infrastructure;
using Microsoft.EntityFrameworkCore;

namespace Studim.Api.Tests.Integration.Endpoints;

public class DocumentEndpointsTests(StudimApiFactory factory) : IClassFixture<StudimApiFactory>, IAsyncLifetime
{
    private readonly HttpClient _client = factory.CreateClient();

    public async Task InitializeAsync()
    {
        await factory.ResetDatabaseAsync();
    }

    public Task DisposeAsync() => Task.CompletedTask;

    #region POST /documents/types

    [Fact]
    public async Task CreateDocumentType_WithValidRequest_ShouldReturn201()
    {
        // Arrange
        var request = new CreateDocumentTypeRequest("Passport", "PASSPORT", "Identity document");

        // Act
        var response = await _client.PostAsJsonAsync("/documents/types", request);

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.Created);

        var result = await response.Content.ReadFromJsonAsync<CreateDocumentTypeResponse>();
        result.Should().NotBeNull();
        result!.Name.Should().Be("Passport");
        result.Code.Should().Be("PASSPORT");
        result.Description.Should().Be("Identity document");
    }

    [Fact]
    public async Task CreateDocumentType_WithDuplicateCode_ShouldReturn409()
    {
        // Arrange
        await CreateDocumentTypeAsync("Existing", "DUPLICATE");
        var request = new CreateDocumentTypeRequest("New Type", "DUPLICATE", null);

        // Act
        var response = await _client.PostAsJsonAsync("/documents/types", request);

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.Conflict);
    }

    [Fact]
    public async Task CreateDocumentType_WithEmptyName_ShouldReturn400()
    {
        // Arrange
        var request = new CreateDocumentTypeRequest("", "CODE", null);

        // Act
        var response = await _client.PostAsJsonAsync("/documents/types", request);

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.BadRequest);
    }

    #endregion

    #region GET /documents/types

    [Fact]
    public async Task GetAllDocumentTypes_ShouldReturnPaginatedList()
    {
        // Arrange
        await CreateDocumentTypeAsync("Passport", "PASSPORT");
        await CreateDocumentTypeAsync("Visa", "VISA");
        await CreateDocumentTypeAsync("Diploma", "DIPLOMA");

        // Act
        var response = await _client.GetAsync("/documents/types");

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.OK);

        var result = await response.Content.ReadFromJsonAsync<PaginatedResponse<GetDocumentTypeResponse>>();
        result.Should().NotBeNull();
        result!.Items.Should().HaveCount(3);
        result.Pagination.Total.Should().Be(3);
    }

    [Fact]
    public async Task GetAllDocumentTypes_WithPagination_ShouldReturnCorrectPage()
    {
        // Arrange
        for (int i = 1; i <= 15; i++)
        {
            await CreateDocumentTypeAsync($"Type {i}", $"TYPE{i}");
        }

        // Act
        var response = await _client.GetAsync("/documents/types?page=2&limit=5");

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.OK);

        var result = await response.Content.ReadFromJsonAsync<PaginatedResponse<GetDocumentTypeResponse>>();
        result.Should().NotBeNull();
        result!.Items.Should().HaveCount(5);
        result.Pagination.Page.Should().Be(2);
        result.Pagination.TotalPages.Should().Be(3);
    }

    #endregion

    #region GET /documents/types/{id}

    [Fact]
    public async Task GetDocumentType_WithValidId_ShouldReturn200()
    {
        // Arrange
        var typeId = await CreateDocumentTypeAsync("Passport", "PASSPORT");

        // Act
        var response = await _client.GetAsync($"/documents/types/{typeId}");

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.OK);

        var result = await response.Content.ReadFromJsonAsync<GetDocumentTypeDetailResponse>();
        result.Should().NotBeNull();
        result!.Name.Should().Be("Passport");
        result.Code.Should().Be("PASSPORT");
    }

    [Fact]
    public async Task GetDocumentType_WithInvalidId_ShouldReturn404()
    {
        // Act
        var response = await _client.GetAsync("/documents/types/999");

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.NotFound);
    }

    #endregion

    #region PUT /documents/types/{id}

    [Fact]
    public async Task UpdateDocumentType_WithValidRequest_ShouldReturn200()
    {
        // Arrange
        var typeId = await CreateDocumentTypeAsync("Old Name", "CODE");
        var request = new UpdateDocumentTypeRequest("New Name", "Updated description");

        // Act
        var response = await _client.PutAsJsonAsync($"/documents/types/{typeId}", request);

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.OK);

        var result = await response.Content.ReadFromJsonAsync<UpdateDocumentTypeResponse>();
        result.Should().NotBeNull();
        result!.Name.Should().Be("New Name");
        result.Description.Should().Be("Updated description");
    }

    [Fact]
    public async Task UpdateDocumentType_WithInvalidId_ShouldReturn404()
    {
        // Arrange
        var request = new UpdateDocumentTypeRequest("Name", "Description");

        // Act
        var response = await _client.PutAsJsonAsync("/documents/types/999", request);

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.NotFound);
    }

    #endregion

    #region POST /documents/requirements

    [Fact]
    public async Task CreateDocumentRequirement_WithValidRequest_ShouldReturn201()
    {
        // Arrange
        var typeId = await CreateDocumentTypeAsync("Passport", "PASSPORT");
        var request = new CreateDocumentRequirementRequest(
            typeId,
            StudentStatus.Application,
            IsMandatory: true,
            IsRequiredPhysicalCopy: false,
            DeadlineAt: null);

        // Act
        var response = await _client.PostAsJsonAsync("/documents/requirements", request);

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.Created);

        var result = await response.Content.ReadFromJsonAsync<CreateDocumentRequirementResponse>();
        result.Should().NotBeNull();
        result!.DocumentTypeId.Should().Be(typeId);
        result.IsMandatory.Should().BeTrue();
    }

    [Fact]
    public async Task CreateDocumentRequirement_WithNonExistentType_ShouldReturn404()
    {
        // Arrange
        var request = new CreateDocumentRequirementRequest(
            999,
            StudentStatus.Application,
            IsMandatory: true,
            IsRequiredPhysicalCopy: false,
            DeadlineAt: null);

        // Act
        var response = await _client.PostAsJsonAsync("/documents/requirements", request);

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.NotFound);
    }

    #endregion

    #region GET /documents/requirements

    [Fact]
    public async Task GetAllDocumentRequirements_ShouldReturnPaginatedList()
    {
        // Arrange
        var typeId = await CreateDocumentTypeAsync("Passport", "PASSPORT");
        await CreateDocumentRequirementAsync(typeId, StudentStatus.Application);
        await CreateDocumentRequirementAsync(typeId, StudentStatus.Relocation);

        // Act
        var response = await _client.GetAsync("/documents/requirements");

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.OK);

        var result = await response.Content.ReadFromJsonAsync<PaginatedResponse<GetAllDocumentRequirementsResponse>>();
        result.Should().NotBeNull();
        result!.Items.Should().HaveCount(2);
    }

    #endregion

    #region GET /documents/requirements/{id}

    [Fact]
    public async Task GetDocumentRequirement_WithValidId_ShouldReturn200()
    {
        // Arrange
        var typeId = await CreateDocumentTypeAsync("Passport", "PASSPORT");
        var requirementId = await CreateDocumentRequirementAsync(typeId, StudentStatus.Application);

        // Act
        var response = await _client.GetAsync($"/documents/requirements/{requirementId}");

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.OK);

        var result = await response.Content.ReadFromJsonAsync<GetDocumentRequirementResponse>();
        result.Should().NotBeNull();
        result!.RequiredForStatus.Should().Be(StudentStatus.Application);
    }

    [Fact]
    public async Task GetDocumentRequirement_WithInvalidId_ShouldReturn404()
    {
        // Act
        var response = await _client.GetAsync("/documents/requirements/999");

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.NotFound);
    }

    #endregion

    #region PUT /documents/requirements/{id}

    [Fact]
    public async Task UpdateDocumentRequirement_WithValidRequest_ShouldReturn200()
    {
        // Arrange
        var typeId = await CreateDocumentTypeAsync("Passport", "PASSPORT");
        var requirementId = await CreateDocumentRequirementAsync(typeId, StudentStatus.Application, isMandatory: false);
        
        var request = new UpdateDocumentRequirementRequest(
            DocumentTypeId: typeId,
            RequiredForStatus: StudentStatus.Application,
            IsMandatory: true,
            IsRequiredPhysicalCopy: true,
            DeadlineAt: DateOnly.FromDateTime(DateTime.UtcNow.AddMonths(1)));

        // Act
        var response = await _client.PutAsJsonAsync($"/documents/requirements/{requirementId}", request);

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.OK);

        var result = await response.Content.ReadFromJsonAsync<UpdateDocumentRequirementResponse>();
        result.Should().NotBeNull();
        result!.IsMandatory.Should().BeTrue();
        result.IsRequiredPhysicalCopy.Should().BeTrue();
    }

    #endregion

    #region Helper Methods

    private async Task<long> CreateDocumentTypeAsync(string name, string code)
    {
        using var scope = factory.Services.CreateScope();
        var dbContext = scope.ServiceProvider.GetRequiredService<AppDbContext>();

        var documentType = DocumentType.Create(name, code, null);
        dbContext.DocumentTypes.Add(documentType);
        await dbContext.SaveChangesAsync();

        return documentType.Id;
    }

    private async Task<long> CreateDocumentRequirementAsync(
        long documentTypeId,
        StudentStatus status,
        bool isMandatory = true)
    {
        using var scope = factory.Services.CreateScope();
        var dbContext = scope.ServiceProvider.GetRequiredService<AppDbContext>();

        var requirement = DocumentRequirement.Create(
            status,
            documentTypeId,
            isMandatory,
            isRequiredPhysicalCopy: false,
            deadline: null);
        dbContext.DocumentRequirements.Add(requirement);
        await dbContext.SaveChangesAsync();

        return requirement.Id;
    }

    private async Task<long> CreateStudentAsync(string firstName, string lastName)
    {
        using var scope = factory.Services.CreateScope();
        var dbContext = scope.ServiceProvider.GetRequiredService<AppDbContext>();

        // create invitaiton 
        var inviation = Invitation.Create(firstName, UserRole.Student);
        dbContext.Invitations.Add(inviation);
        await dbContext.SaveChangesAsync();
        
        var user = User.Create("email@gmail.com", UserRole.Student, ExternalProvider.Google, "google-id-123", inviation.Id);
        dbContext.Users.Add(user);
        await dbContext.SaveChangesAsync();
        
        var student = Student.CreateFromInvitation(firstName, lastName, user.Id);
        dbContext.Students.Add(student);
        await dbContext.SaveChangesAsync();

        return student.Id;
    }

    private async Task<long> CreateStudentDocumentAsync(long studentId, long requirementId)
    {
        using var scope = factory.Services.CreateScope();
        var dbContext = scope.ServiceProvider.GetRequiredService<AppDbContext>();

        var document = StudentDocument.Create(studentId, requirementId);
        dbContext.StudentDocuments.Add(document);
        await dbContext.SaveChangesAsync();

        return document.Id;
    }

    #endregion

    #region PATCH /documents/{documentId}/state - Status Change Tests

    [Fact]
    public async Task UpdateDocumentState_WithValidTransition_ShouldReturn200()
    {
        // Arrange
        var typeId = await CreateDocumentTypeAsync("Passport", "PASSPORT");
        var requirementId = await CreateDocumentRequirementAsync(typeId, StudentStatus.Application);
        var studentId = await CreateStudentAsync("John", "Doe");
        var documentId = await CreateStudentDocumentAsync(studentId, requirementId);

        var request = new UpdateDocumentStateRequest(DocumentState.Uploaded);

        // Act
        var response = await _client.PatchAsJsonAsync($"/documents/{documentId}/states", request);

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.OK);

        var result = await response.Content.ReadFromJsonAsync<UpdateDocumentStateResponse>();
        result.Should().NotBeNull();
        result!.State.Should().Be(DocumentState.Uploaded);
    }

    [Fact]
    public async Task UpdateDocumentState_WithInvalidTransition_ShouldReturn400()
    {
        // Arrange
        var typeId = await CreateDocumentTypeAsync("Passport", "PASSPORT");
        var requirementId = await CreateDocumentRequirementAsync(typeId, StudentStatus.Application);
        var studentId = await CreateStudentAsync("John", "Doe");
        var documentId = await CreateStudentDocumentAsync(studentId, requirementId);

        // Invalid: Pending -> Approved (should go through Uploaded first)
        var request = new UpdateDocumentStateRequest(DocumentState.Approved);

        // Act
        var response = await _client.PatchAsJsonAsync($"/documents/{documentId}/states", request);

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.BadRequest);
    }

    [Fact]
    public async Task UpdateDocumentState_WithNonExistentDocument_ShouldReturn404()
    {
        // Arrange
        var request = new UpdateDocumentStateRequest(DocumentState.Uploaded);

        // Act
        var response = await _client.PatchAsJsonAsync("/documents/999/states", request);

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.NotFound);
    }

    #endregion

    #region Document Status History Integration Tests

    [Fact]
    public async Task UpdateDocumentState_ShouldCreateStateHistoryEntry()
    {
        // Arrange
        var typeId = await CreateDocumentTypeAsync("Passport", "PASSPORT");
        var requirementId = await CreateDocumentRequirementAsync(typeId, StudentStatus.Application);
        var studentId = await CreateStudentAsync("John", "Doe");
        var documentId = await CreateStudentDocumentAsync(studentId, requirementId);

        var request = new UpdateDocumentStateRequest(DocumentState.Uploaded);

        // Act
        await _client.PatchAsJsonAsync($"/documents/{documentId}/states", request);

        // Assert
        using var scope = factory.Services.CreateScope();
        var dbContext = scope.ServiceProvider.GetRequiredService<AppDbContext>();

        var historyEntries = await dbContext.DocumentStateHistory
            .Where(h => h.DocumentId == documentId)
            .ToListAsync();

        historyEntries.Should().HaveCount(1);
        historyEntries[0].FromState.Should().Be(DocumentState.Pending);
        historyEntries[0].ToState.Should().Be(DocumentState.Uploaded);
    }

    [Fact]
    public async Task UpdateDocumentState_MultipleTransitions_ShouldTrackAllHistory()
    {
        // Arrange
        var typeId = await CreateDocumentTypeAsync("Passport", "PASSPORT");
        var requirementId = await CreateDocumentRequirementAsync(typeId, StudentStatus.Application);
        var studentId = await CreateStudentAsync("John", "Doe");
        var documentId = await CreateStudentDocumentAsync(studentId, requirementId);

        // Act - Perform multiple state transitions
        await _client.PatchAsJsonAsync($"/documents/{documentId}/states",
            new UpdateDocumentStateRequest(DocumentState.Uploaded));
        await _client.PatchAsJsonAsync($"/documents/{documentId}/states",
            new UpdateDocumentStateRequest(DocumentState.Sent));
        await _client.PatchAsJsonAsync($"/documents/{documentId}/states",
            new UpdateDocumentStateRequest(DocumentState.Received));
        await _client.PatchAsJsonAsync($"/documents/{documentId}/states",
            new UpdateDocumentStateRequest(DocumentState.Approved));

        // Assert
        using var scope = factory.Services.CreateScope();
        var dbContext = scope.ServiceProvider.GetRequiredService<AppDbContext>();

        var historyEntries = await dbContext.DocumentStateHistory
            .Where(h => h.DocumentId == documentId)
            .OrderBy(h => h.CreatedAt)
            .ToListAsync();

        historyEntries.Should().HaveCount(4);

        historyEntries[0].FromState.Should().Be(DocumentState.Pending);
        historyEntries[0].ToState.Should().Be(DocumentState.Uploaded);

        historyEntries[1].FromState.Should().Be(DocumentState.Uploaded);
        historyEntries[1].ToState.Should().Be(DocumentState.Sent);

        historyEntries[2].FromState.Should().Be(DocumentState.Sent);
        historyEntries[2].ToState.Should().Be(DocumentState.Received);

        historyEntries[3].FromState.Should().Be(DocumentState.Received);
        historyEntries[3].ToState.Should().Be(DocumentState.Approved);
    }

    [Fact]
    public async Task UpdateDocumentState_WithRejectionAndResubmission_ShouldTrackFullHistory()
    {
        // Arrange
        var typeId = await CreateDocumentTypeAsync("Passport", "PASSPORT");
        var requirementId = await CreateDocumentRequirementAsync(typeId, StudentStatus.Application);
        var studentId = await CreateStudentAsync("John", "Doe");
        var documentId = await CreateStudentDocumentAsync(studentId, requirementId);

        // Act - First submission rejected, then resubmitted
        await _client.PatchAsJsonAsync($"/documents/{documentId}/states",
            new UpdateDocumentStateRequest(DocumentState.Uploaded));
        await _client.PatchAsJsonAsync($"/documents/{documentId}/states",
            new UpdateDocumentStateRequest(DocumentState.Rejected));
        await _client.PatchAsJsonAsync($"/documents/{documentId}/states",
            new UpdateDocumentStateRequest(DocumentState.Uploaded));
        await _client.PatchAsJsonAsync($"/documents/{documentId}/states",
            new UpdateDocumentStateRequest(DocumentState.Approved));

        // Assert
        using var scope = factory.Services.CreateScope();
        var dbContext = scope.ServiceProvider.GetRequiredService<AppDbContext>();

        var historyEntries = await dbContext.DocumentStateHistory
            .Where(h => h.DocumentId == documentId)
            .OrderBy(h => h.CreatedAt)
            .ToListAsync();

        historyEntries.Should().HaveCount(4);

        historyEntries[0].FromState.Should().Be(DocumentState.Pending);
        historyEntries[0].ToState.Should().Be(DocumentState.Uploaded);

        historyEntries[1].FromState.Should().Be(DocumentState.Uploaded);
        historyEntries[1].ToState.Should().Be(DocumentState.Rejected);

        historyEntries[2].FromState.Should().Be(DocumentState.Rejected);
        historyEntries[2].ToState.Should().Be(DocumentState.Uploaded);

        historyEntries[3].FromState.Should().Be(DocumentState.Uploaded);
        historyEntries[3].ToState.Should().Be(DocumentState.Approved);
    }

    [Fact]
    public async Task UpdateDocumentState_InvalidTransition_ShouldNotCreateHistoryEntry()
    {
        // Arrange
        var typeId = await CreateDocumentTypeAsync("Passport", "PASSPORT");
        var requirementId = await CreateDocumentRequirementAsync(typeId, StudentStatus.Application);
        var studentId = await CreateStudentAsync("John", "Doe");
        var documentId = await CreateStudentDocumentAsync(studentId, requirementId);

        // Act - Invalid transition from Pending to Approved
        await _client.PatchAsJsonAsync($"/documents/{documentId}/states",
            new UpdateDocumentStateRequest(DocumentState.Approved));

        // Assert
        using var scope = factory.Services.CreateScope();
        var dbContext = scope.ServiceProvider.GetRequiredService<AppDbContext>();

        var historyEntries = await dbContext.DocumentStateHistory
            .Where(h => h.DocumentId == documentId)
            .ToListAsync();

        historyEntries.Should().BeEmpty();
    }

    [Fact]
    public async Task UpdateDocumentState_StateHistoryEntry_ShouldHaveCorrectTimestamp()
    {
        // Arrange
        var typeId = await CreateDocumentTypeAsync("Passport", "PASSPORT");
        var requirementId = await CreateDocumentRequirementAsync(typeId, StudentStatus.Application);
        var studentId = await CreateStudentAsync("John", "Doe");
        var documentId = await CreateStudentDocumentAsync(studentId, requirementId);

        var beforeStateChange = DateTime.UtcNow;

        // Act
        await _client.PatchAsJsonAsync($"/documents/{documentId}/states",
            new UpdateDocumentStateRequest(DocumentState.Uploaded));

        var afterStateChange = DateTime.UtcNow;

        // Assert
        using var scope = factory.Services.CreateScope();
        var dbContext = scope.ServiceProvider.GetRequiredService<AppDbContext>();

        var historyEntry = await dbContext.DocumentStateHistory
            .FirstAsync(h => h.DocumentId == documentId);

        historyEntry.CreatedAt.Should().BeOnOrAfter(beforeStateChange);
        historyEntry.CreatedAt.Should().BeOnOrBefore(afterStateChange);
    }

    #endregion
}
