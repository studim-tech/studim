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
using Studim.Api.Features.Document.UpdateType;
using Studim.Api.Infrastructure;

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

    #endregion
}
