using FluentValidation;
using FluentValidation.Results;
using Microsoft.EntityFrameworkCore;
using Studim.Api.Domain;
using Studim.Api.Features.Document.CreateRequirement;
using Studim.Api.Infrastructure;

namespace Studim.Api.Tests.Unit.Handlers;

public class CreateDocumentRequirementHandlerTests : IDisposable
{
    private readonly AppDbContext _dbContext;
    private readonly Mock<IValidator<CreateDocumentRequirementRequest>> _validatorMock;
    private readonly CreateDocumentRequirementHandler _handler;

    public CreateDocumentRequirementHandlerTests()
    {
        var options = new DbContextOptionsBuilder<AppDbContext>()
            .UseInMemoryDatabase(databaseName: Guid.NewGuid().ToString())
            .Options;

        _dbContext = new AppDbContext(options);
        _validatorMock = new Mock<IValidator<CreateDocumentRequirementRequest>>();
        _handler = new CreateDocumentRequirementHandler(_validatorMock.Object, _dbContext);

        // Default: validation passes
        _validatorMock
            .Setup(v => v.ValidateAsync(It.IsAny<CreateDocumentRequirementRequest>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(new ValidationResult());
    }

    public void Dispose()
    {
        _dbContext.Database.EnsureDeleted();
        _dbContext.Dispose();
    }

    private async Task<DocumentType> CreateDocumentTypeAsync()
    {
        var documentType = DocumentType.Create("Passport", "PASSPORT", null);
        _dbContext.DocumentTypes.Add(documentType);
        await _dbContext.SaveChangesAsync();
        return documentType;
    }

    #region Success Scenarios

    [Fact]
    public async Task HandleAsync_WithValidRequest_ShouldCreateRequirement()
    {
        // Arrange
        var documentType = await CreateDocumentTypeAsync();
        var request = new CreateDocumentRequirementRequest(
            documentType.Id,
            StudentStatus.Application,
            IsMandatory: true,
            IsRequiredPhysicalCopy: false,
            DeadlineAt: null);

        // Act
        var result = await _handler.HandleAsync(request, CancellationToken.None);

        // Assert
        result.IsSuccess.Should().BeTrue();
        result.Value.DocumentTypeId.Should().Be(documentType.Id);
        result.Value.RequiredForStatus.Should().Be(StudentStatus.Application);
        result.Value.IsMandatory.Should().BeTrue();
        result.Value.IsRequiredPhysicalCopy.Should().BeFalse();
    }

    [Fact]
    public async Task HandleAsync_WithDeadline_ShouldSetDeadline()
    {
        // Arrange
        var documentType = await CreateDocumentTypeAsync();
        var deadline = DateOnly.FromDateTime(DateTime.UtcNow.AddDays(30));
        var request = new CreateDocumentRequirementRequest(
            documentType.Id,
            StudentStatus.Relocation,
            IsMandatory: true,
            IsRequiredPhysicalCopy: true,
            DeadlineAt: deadline);

        // Act
        var result = await _handler.HandleAsync(request, CancellationToken.None);

        // Assert
        result.IsSuccess.Should().BeTrue();
        result.Value.DeadlineAt.Should().Be(deadline);
        result.Value.IsRequiredPhysicalCopy.Should().BeTrue();
    }

    [Fact]
    public async Task HandleAsync_WithValidRequest_ShouldPersistToDatabase()
    {
        // Arrange
        var documentType = await CreateDocumentTypeAsync();
        var request = new CreateDocumentRequirementRequest(
            documentType.Id,
            StudentStatus.Legalization,
            IsMandatory: false,
            IsRequiredPhysicalCopy: true,
            DeadlineAt: null);

        // Act
        await _handler.HandleAsync(request, CancellationToken.None);

        // Assert
        var requirement = await _dbContext.DocumentRequirements.FirstOrDefaultAsync();
        requirement.Should().NotBeNull();
        requirement!.DocumentTypeId.Should().Be(documentType.Id);
        requirement.RequiredForStatus.Should().Be(StudentStatus.Legalization);
    }

    #endregion

    #region Validation Failure Scenarios

    [Fact]
    public async Task HandleAsync_WithInvalidRequest_ShouldReturnValidationError()
    {
        // Arrange
        var validationFailure = new ValidationFailure("DocumentTypeId", "DocumentTypeId is required.");
        _validatorMock
            .Setup(v => v.ValidateAsync(It.IsAny<CreateDocumentRequirementRequest>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(new ValidationResult([validationFailure]));

        var request = new CreateDocumentRequirementRequest(0, StudentStatus.Application, true, false, null);

        // Act
        var result = await _handler.HandleAsync(request, CancellationToken.None);

        // Assert
        result.IsFailure.Should().BeTrue();
        result.Error.Code.Should().Be("Validation");
    }

    #endregion

    #region NotFound Scenarios

    [Fact]
    public async Task HandleAsync_WithNonExistentDocumentType_ShouldReturnNotFoundError()
    {
        // Arrange
        var request = new CreateDocumentRequirementRequest(
            999, // Non-existent
            StudentStatus.Application,
            IsMandatory: true,
            IsRequiredPhysicalCopy: false,
            DeadlineAt: null);

        // Act
        var result = await _handler.HandleAsync(request, CancellationToken.None);

        // Assert
        result.IsFailure.Should().BeTrue();
        result.Error.Code.Should().Be("NotFound");
        result.Error.Description.Should().Contain("999");
    }

    #endregion
}
