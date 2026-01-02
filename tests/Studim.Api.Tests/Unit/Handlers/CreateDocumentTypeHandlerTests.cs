using FluentValidation;
using FluentValidation.Results;
using Microsoft.EntityFrameworkCore;
using Studim.Api.Domain;
using Studim.Api.Features.Document.CreateType;
using Studim.Api.Infrastructure;

namespace Studim.Api.Tests.Unit.Handlers;

public class CreateDocumentTypeHandlerTests : IDisposable
{
    private readonly AppDbContext _dbContext;
    private readonly Mock<IValidator<CreateDocumentTypeRequest>> _validatorMock;
    private readonly CreateDocumentTypeHandler _handler;

    public CreateDocumentTypeHandlerTests()
    {
        var options = new DbContextOptionsBuilder<AppDbContext>()
            .UseInMemoryDatabase(databaseName: Guid.NewGuid().ToString())
            .Options;

        _dbContext = new AppDbContext(options);
        _validatorMock = new Mock<IValidator<CreateDocumentTypeRequest>>();
        _handler = new CreateDocumentTypeHandler(_validatorMock.Object, _dbContext);

        // Default: validation passes
        _validatorMock
            .Setup(v => v.ValidateAsync(It.IsAny<CreateDocumentTypeRequest>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(new ValidationResult());
    }

    public void Dispose()
    {
        _dbContext.Database.EnsureDeleted();
        _dbContext.Dispose();
    }

    #region Success Scenarios

    [Fact]
    public async Task HandleAsync_WithValidRequest_ShouldCreateDocumentType()
    {
        // Arrange
        var request = new CreateDocumentTypeRequest("Passport", "PASSPORT", "Identity document");

        // Act
        var result = await _handler.HandleAsync(request, CancellationToken.None);

        // Assert
        result.IsSuccess.Should().BeTrue();
        result.Value.Name.Should().Be("Passport");
        result.Value.Code.Should().Be("PASSPORT");
        result.Value.Description.Should().Be("Identity document");
    }

    [Fact]
    public async Task HandleAsync_WithValidRequest_ShouldPersistToDatabase()
    {
        // Arrange
        var request = new CreateDocumentTypeRequest("Passport", "PASSPORT", null);

        // Act
        await _handler.HandleAsync(request, CancellationToken.None);

        // Assert
        var documentType = await _dbContext.DocumentTypes.FirstOrDefaultAsync();
        documentType.Should().NotBeNull();
        documentType!.Name.Should().Be("Passport");
        documentType.Code.Should().Be("PASSPORT");
    }

    [Fact]
    public async Task HandleAsync_WithLowercaseCode_ShouldNormalizeToUppercase()
    {
        // Arrange
        var request = new CreateDocumentTypeRequest("Passport", "passport", null);

        // Act
        var result = await _handler.HandleAsync(request, CancellationToken.None);

        // Assert
        result.IsSuccess.Should().BeTrue();
        
        var documentType = await _dbContext.DocumentTypes.FirstOrDefaultAsync();
        documentType!.Code.Should().Be("PASSPORT");
    }

    #endregion

    #region Validation Failure Scenarios

    [Fact]
    public async Task HandleAsync_WithInvalidRequest_ShouldReturnValidationError()
    {
        // Arrange
        var validationFailure = new ValidationFailure("Name", "Name is required.");
        _validatorMock
            .Setup(v => v.ValidateAsync(It.IsAny<CreateDocumentTypeRequest>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(new ValidationResult([validationFailure]));

        var request = new CreateDocumentTypeRequest("", "CODE", null);

        // Act
        var result = await _handler.HandleAsync(request, CancellationToken.None);

        // Assert
        result.IsFailure.Should().BeTrue();
        result.Error.Code.Should().Be("Validation");
    }

    #endregion

    #region Conflict Scenarios

    [Fact]
    public async Task HandleAsync_WithDuplicateCode_ShouldReturnConflictError()
    {
        // Arrange
        var existingType = DocumentType.Create("Existing", "DUPLICATE", null);
        _dbContext.DocumentTypes.Add(existingType);
        await _dbContext.SaveChangesAsync();

        var request = new CreateDocumentTypeRequest("New Type", "DUPLICATE", null);

        // Act
        var result = await _handler.HandleAsync(request, CancellationToken.None);

        // Assert
        result.IsFailure.Should().BeTrue();
        result.Error.Code.Should().Be("Conflict");
        result.Error.Description.Should().Contain("DUPLICATE");
    }

    [Fact]
    public async Task HandleAsync_WithDuplicateCodeDifferentCase_ShouldReturnConflictError()
    {
        // Arrange
        var existingType = DocumentType.Create("Existing", "PASSPORT", null);
        _dbContext.DocumentTypes.Add(existingType);
        await _dbContext.SaveChangesAsync();

        var request = new CreateDocumentTypeRequest("New Passport", "passport", null);

        // Act
        var result = await _handler.HandleAsync(request, CancellationToken.None);

        // Assert
        result.IsFailure.Should().BeTrue();
        result.Error.Code.Should().Be("Conflict");
    }

    #endregion
}
