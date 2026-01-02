using Studim.Api.Domain;
using Studim.Api.Features.Document.CreateRequirement;

namespace Studim.Api.Tests.Unit.Validators;

public class CreateDocumentRequirementValidatorTests
{
    private readonly CreateDocumentRequirementValidator _validator = new();

    #region DocumentTypeId Validation

    [Fact]
    public async Task Validate_WithValidDocumentTypeId_ShouldPass()
    {
        // Arrange
        var request = new CreateDocumentRequirementRequest(1, StudentStatus.Application, true, false, null);

        // Act
        var result = await _validator.ValidateAsync(request);

        // Assert
        result.IsValid.Should().BeTrue();
    }

    [Fact]
    public async Task Validate_WithZeroDocumentTypeId_ShouldFail()
    {
        // Arrange
        var request = new CreateDocumentRequirementRequest(0, StudentStatus.Application, true, false, null);

        // Act
        var result = await _validator.ValidateAsync(request);

        // Assert
        result.IsValid.Should().BeFalse();
        result.Errors.Should().Contain(e => e.PropertyName == "DocumentTypeId");
    }

    [Fact]
    public async Task Validate_WithNegativeDocumentTypeId_ShouldFail()
    {
        // Arrange
        var request = new CreateDocumentRequirementRequest(-1, StudentStatus.Application, true, false, null);

        // Act
        var result = await _validator.ValidateAsync(request);

        // Assert
        result.IsValid.Should().BeFalse();
        result.Errors.Should().Contain(e => e.PropertyName == "DocumentTypeId");
    }

    #endregion

    #region RequiredForStatus Validation

    [Theory]
    [InlineData(StudentStatus.Application)]
    [InlineData(StudentStatus.Relocation)]
    [InlineData(StudentStatus.Legalization)]
    [InlineData(StudentStatus.Completed)]
    public async Task Validate_WithValidStatus_ShouldPass(StudentStatus status)
    {
        // Arrange
        var request = new CreateDocumentRequirementRequest(1, status, true, false, null);

        // Act
        var result = await _validator.ValidateAsync(request);

        // Assert
        result.IsValid.Should().BeTrue();
    }

    [Fact]
    public async Task Validate_WithInvalidStatus_ShouldFail()
    {
        // Arrange
        var request = new CreateDocumentRequirementRequest(1, (StudentStatus)999, true, false, null);

        // Act
        var result = await _validator.ValidateAsync(request);

        // Assert
        result.IsValid.Should().BeFalse();
        result.Errors.Should().Contain(e => e.PropertyName == "RequiredForStatus");
    }

    #endregion

    #region DeadlineAt Validation

    [Fact]
    public async Task Validate_WithNullDeadline_ShouldPass()
    {
        // Arrange
        var request = new CreateDocumentRequirementRequest(1, StudentStatus.Application, true, false, null);

        // Act
        var result = await _validator.ValidateAsync(request);

        // Assert
        result.IsValid.Should().BeTrue();
    }

    [Fact]
    public async Task Validate_WithFutureDeadline_ShouldPass()
    {
        // Arrange
        var futureDate = DateOnly.FromDateTime(DateTime.UtcNow.AddDays(30));
        var request = new CreateDocumentRequirementRequest(1, StudentStatus.Application, true, false, futureDate);

        // Act
        var result = await _validator.ValidateAsync(request);

        // Assert
        result.IsValid.Should().BeTrue();
    }

    #endregion

    #region Combined Validation

    [Fact]
    public async Task Validate_WithAllValidFields_ShouldPass()
    {
        // Arrange
        var request = new CreateDocumentRequirementRequest(
            DocumentTypeId: 1,
            RequiredForStatus: StudentStatus.Relocation,
            IsMandatory: true,
            IsRequiredPhysicalCopy: true,
            DeadlineAt: DateOnly.FromDateTime(DateTime.UtcNow.AddMonths(1)));

        // Act
        var result = await _validator.ValidateAsync(request);

        // Assert
        result.IsValid.Should().BeTrue();
    }

    #endregion
}
