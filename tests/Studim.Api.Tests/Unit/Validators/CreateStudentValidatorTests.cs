using Studim.Api.Features.Student.CreateStudent;

namespace Studim.Api.Tests.Unit.Validators;

public class CreateStudentValidatorTests
{
    private readonly CreateStudentValidator _validator = new();

    #region FirstName Validation

    [Theory]
    [InlineData("John")]
    [InlineData("A")]
    [InlineData("Mary Jane")]
    public async Task Validate_WithValidFirstName_ShouldPass(string firstName)
    {
        // Arrange
        var request = new CreateStudentRequest("test@example.com", firstName, "Doe");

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
        var request = new CreateStudentRequest("test@example.com", firstName!, "Doe");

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
        var request = new CreateStudentRequest("test@example.com", longFirstName, "Doe");

        // Act
        var result = await _validator.ValidateAsync(request);

        // Assert
        result.IsValid.Should().BeFalse();
        result.Errors.Should().Contain(e => 
            e.PropertyName == "FirstName" && 
            e.ErrorMessage.Contains("50"));
    }

    [Fact]
    public async Task Validate_WithFirstNameExactly50Characters_ShouldPass()
    {
        // Arrange
        var exactLengthFirstName = new string('a', 50);
        var request = new CreateStudentRequest("test@example.com", exactLengthFirstName, "Doe");

        // Act
        var result = await _validator.ValidateAsync(request);

        // Assert
        result.IsValid.Should().BeTrue();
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
        var request = new CreateStudentRequest("test@example.com", "John", lastName);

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
        var request = new CreateStudentRequest("test@example.com", "John", lastName!);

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
        var request = new CreateStudentRequest("test@example.com", "John", longLastName);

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
        var request = new CreateStudentRequest("test@example.com", "", "");

        // Act
        var result = await _validator.ValidateAsync(request);

        // Assert
        result.IsValid.Should().BeFalse();
        result.Errors.Should().HaveCountGreaterThanOrEqualTo(2);
        result.Errors.Should().Contain(e => e.PropertyName == "FirstName");
        result.Errors.Should().Contain(e => e.PropertyName == "LastName");
    }

    [Fact]
    public async Task Validate_WithAllValidFields_ShouldPass()
    {
        // Arrange
        var request = new CreateStudentRequest("test@example.com", "John", "Doe");

        // Act
        var result = await _validator.ValidateAsync(request);

        // Assert
        result.IsValid.Should().BeTrue();
        result.Errors.Should().BeEmpty();
    }

    #endregion
}
