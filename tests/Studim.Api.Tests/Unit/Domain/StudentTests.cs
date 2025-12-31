using Studim.Api.Domain;

namespace Studim.Api.Tests.Unit.Domain;

public class StudentTests
{
    #region CreateFromInvitation Tests
    
    [Fact]
    public void CreateFromInvitation_WithValidData_ShouldCreateStudent()
    {
        // Arrange
        var email = "test@example.com";
        var firstName = "John";
        var lastName = "Doe";
        var invitationId = 1L;

        // Act
        var student = Student.CreateFromInvitation(email, firstName, lastName, invitationId);

        // Assert
        student.Email.Should().Be("test@example.com");
        student.FirstName.Should().Be("John");
        student.LastName.Should().Be("Doe");
        student.InvitationId.Should().Be(invitationId);
        student.CreatedAt.Should().BeCloseTo(DateTime.UtcNow, TimeSpan.FromSeconds(1));
        student.UpdatedAt.Should().BeNull();
        student.DeletedAt.Should().BeNull();
    }

    [Fact]
    public void CreateFromInvitation_WithUpperCaseEmail_ShouldNormalizeToLowerCase()
    {
        // Arrange
        var email = "TEST@EXAMPLE.COM";

        // Act
        var student = Student.CreateFromInvitation(email, "John", "Doe", 1);

        // Assert
        student.Email.Should().Be("test@example.com");
    }

    [Fact]
    public void CreateFromInvitation_WithWhitespace_ShouldTrimValues()
    {
        // Arrange
        var email = "  test@example.com  ";
        var firstName = "  John  ";
        var lastName = "  Doe  ";

        // Act
        var student = Student.CreateFromInvitation(email, firstName, lastName, 1);

        // Assert
        student.Email.Should().Be("test@example.com");
        student.FirstName.Should().Be("John");
        student.LastName.Should().Be("Doe");
    }

    #endregion

    #region UpdateProfile Tests

    [Fact]
    public void UpdateProfile_WithValidData_ShouldUpdateProperties()
    {
        // Arrange
        var student = Student.CreateFromInvitation("test@example.com", "John", "Doe", 1);
        var newFirstName = "Jane";
        var newLastName = "Smith";

        // Act
        student.UpdateProfile(newFirstName, newLastName);

        // Assert
        student.FirstName.Should().Be("Jane");
        student.LastName.Should().Be("Smith");
        student.UpdatedAt.Should().BeCloseTo(DateTime.UtcNow, TimeSpan.FromSeconds(1));
    }

    [Fact]
    public void UpdateProfile_WithWhitespace_ShouldTrimValues()
    {
        // Arrange
        var student = Student.CreateFromInvitation("test@example.com", "John", "Doe", 1);

        // Act
        student.UpdateProfile("  Jane  ", "  Smith  ");

        // Assert
        student.FirstName.Should().Be("Jane");
        student.LastName.Should().Be("Smith");
    }

    [Fact]
    public void UpdateProfile_ShouldNotChangeEmail()
    {
        // Arrange
        var student = Student.CreateFromInvitation("test@example.com", "John", "Doe", 1);
        var originalEmail = student.Email;

        // Act
        student.UpdateProfile("Jane", "Smith");

        // Assert
        student.Email.Should().Be(originalEmail);
    }

    #endregion

    #region Delete Tests

    [Fact]
    public void Delete_ShouldSetDeletedAt()
    {
        // Arrange
        var student = Student.CreateFromInvitation("test@example.com", "John", "Doe", 1);

        // Act
        student.Delete();

        // Assert
        student.DeletedAt.Should().BeCloseTo(DateTime.UtcNow, TimeSpan.FromSeconds(1));
    }

    [Fact]
    public void Delete_CalledMultipleTimes_ShouldUpdateDeletedAt()
    {
        // Arrange
        var student = Student.CreateFromInvitation("test@example.com", "John", "Doe", 1);
        student.Delete();
        var firstDeletedAt = student.DeletedAt;
        
        // Small delay to ensure different timestamp
        Thread.Sleep(10);

        // Act
        student.Delete();

        // Assert
        student.DeletedAt.Should().NotBe(firstDeletedAt);
    }

    #endregion
}
