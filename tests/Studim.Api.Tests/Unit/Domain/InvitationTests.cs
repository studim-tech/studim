using Studim.Api.Domain;

namespace Studim.Api.Tests.Unit.Domain;

public class InvitationTests
{
    #region Create Tests

    [Fact]
    public void Create_WithValidData_ShouldCreateInvitation()
    {
        // Arrange
        var email = "test@example.com";
        var token = "abc123";

        // Act
        var invitation = Invitation.Create(email, token);

        // Assert
        invitation.Email.Should().Be("test@example.com");
        invitation.Token.Should().Be("abc123");
        invitation.Status.Should().Be(InvitationStatus.Pending);
        invitation.CreatedAt.Should().BeCloseTo(DateTime.UtcNow, TimeSpan.FromSeconds(1));
        invitation.UpdatedAt.Should().BeNull();
    }

    [Fact]
    public void Create_WithUpperCaseEmail_ShouldNormalizeToLowerCase()
    {
        // Arrange
        var email = "TEST@EXAMPLE.COM";

        // Act
        var invitation = Invitation.Create(email, "token");

        // Assert
        invitation.Email.Should().Be("test@example.com");
    }

    [Fact]
    public void Create_WithWhitespaceInEmail_ShouldTrimEmail()
    {
        // Arrange
        var email = "  test@example.com  ";

        // Act
        var invitation = Invitation.Create(email, "token");

        // Assert
        invitation.Email.Should().Be("test@example.com");
    }

    [Fact]
    public void Create_WithDefaultExpirationDays_ShouldExpireIn7Days()
    {
        // Arrange & Act
        var invitation = Invitation.Create("test@example.com", "token");

        // Assert
        invitation.ExpiresAt.Should().BeCloseTo(DateTime.UtcNow.AddDays(7), TimeSpan.FromSeconds(1));
    }

    [Fact]
    public void Create_WithCustomExpirationDays_ShouldSetCorrectExpiration()
    {
        // Arrange
        var expirationDays = 14;

        // Act
        var invitation = Invitation.Create("test@example.com", "token", expirationDays);

        // Assert
        invitation.ExpiresAt.Should().BeCloseTo(DateTime.UtcNow.AddDays(14), TimeSpan.FromSeconds(1));
    }

    [Fact]
    public void Create_ShouldSetStatusToPending()
    {
        // Act
        var invitation = Invitation.Create("test@example.com", "token");

        // Assert
        invitation.Status.Should().Be(InvitationStatus.Pending);
    }

    #endregion

    #region IsCompleted Tests

    [Fact]
    public void IsCompleted_WhenStatusIsPending_ShouldReturnFalse()
    {
        // Arrange
        var invitation = Invitation.Create("test@example.com", "token");

        // Act & Assert
        invitation.IsCompleted.Should().BeFalse();
    }

    [Fact]
    public void IsCompleted_WhenStatusIsCompleted_ShouldReturnTrue()
    {
        // Arrange
        var invitation = Invitation.Create("test@example.com", "token");
        invitation.Complete();

        // Act & Assert
        invitation.IsCompleted.Should().BeTrue();
    }

    [Fact]
    public void IsCompleted_WhenStatusIsCancelled_ShouldReturnFalse()
    {
        // Arrange
        var invitation = Invitation.Create("test@example.com", "token");
        invitation.Cancel();

        // Act & Assert
        invitation.IsCompleted.Should().BeFalse();
    }

    #endregion

    #region Complete Tests

    [Fact]
    public void Complete_ShouldSetStatusToCompleted()
    {
        // Arrange
        var invitation = Invitation.Create("test@example.com", "token");

        // Act
        invitation.Complete();

        // Assert
        invitation.Status.Should().Be(InvitationStatus.Completed);
    }

    [Fact]
    public void Complete_ShouldSetUpdatedAt()
    {
        // Arrange
        var invitation = Invitation.Create("test@example.com", "token");

        // Act
        invitation.Complete();

        // Assert
        invitation.UpdatedAt.Should().BeCloseTo(DateTime.UtcNow, TimeSpan.FromSeconds(1));
    }

    #endregion

    #region Cancel Tests

    [Fact]
    public void Cancel_ShouldSetStatusToCancelled()
    {
        // Arrange
        var invitation = Invitation.Create("test@example.com", "token");

        // Act
        invitation.Cancel();

        // Assert
        invitation.Status.Should().Be(InvitationStatus.Cancelled);
    }

    [Fact]
    public void Cancel_ShouldSetUpdatedAt()
    {
        // Arrange
        var invitation = Invitation.Create("test@example.com", "token");

        // Act
        invitation.Cancel();

        // Assert
        invitation.UpdatedAt.Should().BeCloseTo(DateTime.UtcNow, TimeSpan.FromSeconds(1));
    }

    #endregion

    #region Expiration Tests

    [Fact]
    public void ExpiresAt_WithExpiredInvitation_ShouldBeInThePast()
    {
        // Arrange - create invitation that expires immediately
        var invitation = Invitation.Create("test@example.com", "token", 0);

        // Assert
        invitation.ExpiresAt.Should().BeBefore(DateTime.UtcNow.AddMinutes(1));
    }

    #endregion
}
