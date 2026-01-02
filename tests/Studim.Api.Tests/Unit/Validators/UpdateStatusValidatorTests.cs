using FluentValidation.TestHelper;
using Studim.Api.Domain;
using Studim.Api.Features.Student.UpdateStatus;

namespace Studim.Api.Tests.Unit.Validators;

public class UpdateStatusValidatorTests
{
    private readonly UpdateStudentStatusValidator _validator = new();

    [Theory]
    [InlineData(StudentStatus.Application)]
    [InlineData(StudentStatus.Relocation)]
    [InlineData(StudentStatus.Legalization)]
    [InlineData(StudentStatus.Completed)]
    public void Validate_WithValidStatus_ShouldNotHaveError(StudentStatus status)
    {
        // Arrange
        var request = new UpdateStudentStatusRequest(status);

        // Act
        var result = _validator.TestValidate(request);

        // Assert
        result.ShouldNotHaveValidationErrorFor(r => r.Status);
    }

    [Fact]
    public void Validate_WithInvalidStatus_ShouldHaveError()
    {
        // Arrange
        var request = new UpdateStudentStatusRequest((StudentStatus)999);

        // Act
        var result = _validator.TestValidate(request);

        // Assert
        result.ShouldHaveValidationErrorFor(r => r.Status);
    }

    [Fact]
    public void Validate_WithComment_ShouldNotHaveError()
    {
        // Arrange
        var request = new UpdateStudentStatusRequest(StudentStatus.Relocation, "Some comment");

        // Act
        var result = _validator.TestValidate(request);

        // Assert
        result.ShouldNotHaveAnyValidationErrors();
    }

    [Fact]
    public void Validate_WithNullComment_ShouldNotHaveError()
    {
        // Arrange
        var request = new UpdateStudentStatusRequest(StudentStatus.Relocation, null);

        // Act
        var result = _validator.TestValidate(request);

        // Assert
        result.ShouldNotHaveAnyValidationErrors();
    }

    [Fact]
    public void Validate_WithTooLongComment_ShouldHaveError()
    {
        // Arrange
        var longComment = new string('a', 501); // Exceeds 500 character limit
        var request = new UpdateStudentStatusRequest(StudentStatus.Relocation, longComment);

        // Act
        var result = _validator.TestValidate(request);

        // Assert
        result.ShouldHaveValidationErrorFor(r => r.Comment);
    }
}
