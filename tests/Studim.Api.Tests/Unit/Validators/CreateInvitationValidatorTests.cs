using Studim.Api.Features.Invitation.CreateInvitation;

namespace Studim.Api.Tests.Unit.Validators;

public class CreateInvitationValidatorTests
{
    private readonly CreateInvitationValidator _validator = new();

    #region Email Validation

    [Fact]
    public async Task Validate_WithValidEmail_ShouldPass()
    {
        // Arrange
        var request = new CreateInvitationRequest("test@example.com");

        // Act
        var result = await _validator.ValidateAsync(request);

        // Assert
        result.IsValid.Should().BeTrue();
    }

    [Theory]
    [InlineData("")]
    [InlineData(null)]
    [InlineData("   ")]
    public async Task Validate_WithEmptyEmail_ShouldFail(string? email)
    {
        // Arrange
        var request = new CreateInvitationRequest(email!);

        // Act
        var result = await _validator.ValidateAsync(request);

        // Assert
        result.IsValid.Should().BeFalse();
        result.Errors.Should().Contain(e => e.PropertyName == "Email");
    }

    [Theory]
    [InlineData("invalid")]
    [InlineData("invalid@")]
    [InlineData("@example.com")]
    public async Task Validate_WithInvalidEmailFormat_ShouldFail(string email)
    {
        // Arrange
        var request = new CreateInvitationRequest(email);

        // Act
        var result = await _validator.ValidateAsync(request);

        // Assert
        result.IsValid.Should().BeFalse();
        result.Errors.Should().Contain(e => 
            e.PropertyName == "Email" && 
            e.ErrorMessage.Contains("Invalid email format"));
    }

    [Fact]
    public async Task Validate_WithEmailExceeding255Characters_ShouldFail()
    {
        // Arrange
        var longEmail = new string('a', 250) + "@b.com"; // 256 characters
        var request = new CreateInvitationRequest(longEmail);

        // Act
        var result = await _validator.ValidateAsync(request);

        // Assert
        result.IsValid.Should().BeFalse();
        result.Errors.Should().Contain(e => 
            e.PropertyName == "Email" && 
            e.ErrorMessage.Contains("255"));
    }

    [Theory]
    [InlineData("user@example.com")]
    [InlineData("user.name@example.com")]
    [InlineData("user+tag@example.com")]
    [InlineData("user@subdomain.example.com")]
    public async Task Validate_WithVariousValidEmailFormats_ShouldPass(string email)
    {
        // Arrange
        var request = new CreateInvitationRequest(email);

        // Act
        var result = await _validator.ValidateAsync(request);

        // Assert
        result.IsValid.Should().BeTrue();
    }

    #endregion
}
