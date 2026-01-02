using Studim.Api.Domain;
using Studim.Api.Features.Document.CreateType;

namespace Studim.Api.Tests.Unit.Validators;

public class CreateDocumentTypeValidatorTests
{
    private readonly CreateDocumentTypeValidator _validator = new();

    #region Name Validation

    [Fact]
    public async Task Validate_WithValidName_ShouldPass()
    {
        // Arrange
        var request = new CreateDocumentTypeRequest("Passport", "PASSPORT", null);

        // Act
        var result = await _validator.ValidateAsync(request);

        // Assert
        result.IsValid.Should().BeTrue();
    }

    [Fact]
    public async Task Validate_WithEmptyName_ShouldFail()
    {
        // Arrange
        var request = new CreateDocumentTypeRequest("", "PASSPORT", null);

        // Act
        var result = await _validator.ValidateAsync(request);

        // Assert
        result.IsValid.Should().BeFalse();
        result.Errors.Should().Contain(e => e.PropertyName == "Name");
    }

    [Fact]
    public async Task Validate_WithNameExceedingMaxLength_ShouldFail()
    {
        // Arrange
        var longName = new string('A', 201);
        var request = new CreateDocumentTypeRequest(longName, "PASSPORT", null);

        // Act
        var result = await _validator.ValidateAsync(request);

        // Assert
        result.IsValid.Should().BeFalse();
        result.Errors.Should().Contain(e => e.PropertyName == "Name");
    }

    #endregion

    #region Code Validation

    [Fact]
    public async Task Validate_WithValidCode_ShouldPass()
    {
        // Arrange
        var request = new CreateDocumentTypeRequest("Passport", "PASSPORT_ID", null);

        // Act
        var result = await _validator.ValidateAsync(request);

        // Assert
        result.IsValid.Should().BeTrue();
    }

    [Fact]
    public async Task Validate_WithEmptyCode_ShouldFail()
    {
        // Arrange
        var request = new CreateDocumentTypeRequest("Passport", "", null);

        // Act
        var result = await _validator.ValidateAsync(request);

        // Assert
        result.IsValid.Should().BeFalse();
        result.Errors.Should().Contain(e => e.PropertyName == "Code");
    }

    [Fact]
    public async Task Validate_WithCodeExceedingMaxLength_ShouldFail()
    {
        // Arrange
        var longCode = new string('A', 101);
        var request = new CreateDocumentTypeRequest("Passport", longCode, null);

        // Act
        var result = await _validator.ValidateAsync(request);

        // Assert
        result.IsValid.Should().BeFalse();
        result.Errors.Should().Contain(e => e.PropertyName == "Code");
    }

    #endregion

    #region Description Validation

    [Fact]
    public async Task Validate_WithNullDescription_ShouldPass()
    {
        // Arrange
        var request = new CreateDocumentTypeRequest("Passport", "PASSPORT", null);

        // Act
        var result = await _validator.ValidateAsync(request);

        // Assert
        result.IsValid.Should().BeTrue();
    }

    [Fact]
    public async Task Validate_WithValidDescription_ShouldPass()
    {
        // Arrange
        var request = new CreateDocumentTypeRequest("Passport", "PASSPORT", "A valid identity document");

        // Act
        var result = await _validator.ValidateAsync(request);

        // Assert
        result.IsValid.Should().BeTrue();
    }

    [Fact]
    public async Task Validate_WithDescriptionExceedingMaxLength_ShouldFail()
    {
        // Arrange
        var longDescription = new string('A', 501);
        var request = new CreateDocumentTypeRequest("Passport", "PASSPORT", longDescription);

        // Act
        var result = await _validator.ValidateAsync(request);

        // Assert
        result.IsValid.Should().BeFalse();
        result.Errors.Should().Contain(e => e.PropertyName == "Description");
    }

    #endregion
}
