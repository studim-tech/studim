using Studim.Api.Features.Student.UpdateStudent;

namespace Studim.Api.Tests.Unit.Validators;

public class UpdateStudentValidatorTests
{
    private readonly UpdateStudentValidator _validator = new();

    #region FirstName Validation

    [Theory]
    [InlineData("John")]
    [InlineData("A")]
    [InlineData("Mary Jane")]
    public async Task Validate_WithValidFirstName_ShouldPass(string firstName)
    {
        // Arrange
        var request = new UpdateStudentRequest(firstName, "Doe");

        // Act
        var result = await _validator.ValidateAsync(request);

        // Assert
        result.IsValid.Should().BeTrue();
    }

    [Theory]
    [InlineData("")]
    [InlineData(null)]
    [InlineData("   ")]
    public async Task Validate_WithEmptyFirstName_ShouldFail(string? firstName)
    {
        // Arrange
        var request = new UpdateStudentRequest(firstName!, "Doe");

        // Act
        var result = await _validator.ValidateAsync(request);

        // Assert
        result.IsValid.Should().BeFalse();
        result.Errors.Should().Contain(e => e.PropertyName == "FirstName");
    }

    [Fact]
    public async Task Validate_WithFirstNameExceeding50Characters_ShouldFail()
    {
        // Arrange
        var longFirstName = new string('a', 51);
        var request = new UpdateStudentRequest(longFirstName, "Doe");

        // Act
        var result = await _validator.ValidateAsync(request);

        // Assert
        result.IsValid.Should().BeFalse();
        result.Errors.Should().Contain(e => 
            e.PropertyName == "FirstName" && 
            e.ErrorMessage.Contains("50"));
    }

    #endregion

    #region LastName Validation

    [Theory]
    [InlineData("Doe")]
    [InlineData("A")]
    [InlineData("Van Der Berg")]
    public async Task Validate_WithValidLastName_ShouldPass(string lastName)
    {
        // Arrange
        var request = new UpdateStudentRequest("John", lastName);

        // Act
        var result = await _validator.ValidateAsync(request);

        // Assert
        result.IsValid.Should().BeTrue();
    }

    [Theory]
    [InlineData("")]
    [InlineData(null)]
    [InlineData("   ")]
    public async Task Validate_WithEmptyLastName_ShouldFail(string? lastName)
    {
        // Arrange
        var request = new UpdateStudentRequest("John", lastName!);

        // Act
        var result = await _validator.ValidateAsync(request);

        // Assert
        result.IsValid.Should().BeFalse();
        result.Errors.Should().Contain(e => e.PropertyName == "LastName");
    }

    [Fact]
    public async Task Validate_WithLastNameExceeding50Characters_ShouldFail()
    {
        // Arrange
        var longLastName = new string('a', 51);
        var request = new UpdateStudentRequest("John", longLastName);

        // Act
        var result = await _validator.ValidateAsync(request);

        // Assert
        result.IsValid.Should().BeFalse();
        result.Errors.Should().Contain(e => 
            e.PropertyName == "LastName" && 
            e.ErrorMessage.Contains("50"));
    }

    #endregion

    #region Multiple Field Validation

    [Fact]
    public async Task Validate_WithMultipleInvalidFields_ShouldReturnAllErrors()
    {
        // Arrange
        var request = new UpdateStudentRequest("", "");

        // Act
        var result = await _validator.ValidateAsync(request);

        // Assert
        result.IsValid.Should().BeFalse();
        result.Errors.Should().HaveCountGreaterThanOrEqualTo(2);
        result.Errors.Should().Contain(e => e.PropertyName == "FirstName");
        result.Errors.Should().Contain(e => e.PropertyName == "LastName");
    }

    #endregion
}
