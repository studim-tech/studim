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
        student.Status.Should().Be(StudentStatus.Application);
        student.CreatedAt.Should().BeCloseTo(DateTime.UtcNow, TimeSpan.FromSeconds(1));
        student.StatusChangedAt.Should().BeCloseTo(DateTime.UtcNow, TimeSpan.FromSeconds(1));
        student.UpdatedAt.Should().BeNull();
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

    #region ChangeStatus Tests

    [Theory]
    [InlineData(StudentStatus.Application, StudentStatus.Relocation, true)]
    [InlineData(StudentStatus.Application, StudentStatus.Archived, true)]
    [InlineData(StudentStatus.Application, StudentStatus.Legalization, false)]
    [InlineData(StudentStatus.Relocation, StudentStatus.Legalization, true)]
    [InlineData(StudentStatus.Relocation, StudentStatus.Archived, true)]
    [InlineData(StudentStatus.Relocation, StudentStatus.Application, false)]
    [InlineData(StudentStatus.Legalization, StudentStatus.Archived, true)]
    [InlineData(StudentStatus.Legalization, StudentStatus.Relocation, false)]
    [InlineData(StudentStatus.Archived, StudentStatus.Application, false)]
    [InlineData(StudentStatus.Archived, StudentStatus.Relocation, false)]
    [InlineData(StudentStatus.Archived, StudentStatus.Legalization, false)]
    public void ChangeStatus_ShouldValidateTransitions(StudentStatus from, StudentStatus to, bool expected)
    {
        // Arrange
        var student = CreateStudentWithStatus(from);

        // Act
        var result = student.ChangeStatus(to);

        // Assert
        result.Should().Be(expected);
        if (expected)
        {
            student.Status.Should().Be(to);
            student.StatusChangedAt.Should().BeCloseTo(DateTime.UtcNow, TimeSpan.FromSeconds(1));
        }
        else
        {
            student.Status.Should().Be(from);
        }
    }

    [Fact]
    public void ChangeStatus_WhenSuccessful_ShouldUpdateStatusChangedAt()
    {
        // Arrange
        var student = Student.CreateFromInvitation("test@example.com", "John", "Doe", 1);
        var initialStatusChangedAt = student.StatusChangedAt;

        // Act
        Thread.Sleep(10); // Small delay to ensure time difference
        var result = student.ChangeStatus(StudentStatus.Relocation);

        // Assert
        result.Should().BeTrue();
        student.StatusChangedAt.Should().BeAfter(initialStatusChangedAt!.Value);
    }

    [Fact]
    public void ChangeStatus_WhenFailed_ShouldNotUpdateStatusChangedAt()
    {
        // Arrange
        var student = Student.CreateFromInvitation("test@example.com", "John", "Doe", 1);
        var initialStatusChangedAt = student.StatusChangedAt;

        // Act
        var result = student.ChangeStatus(StudentStatus.Legalization); // Invalid transition

        // Assert
        result.Should().BeFalse();
        student.StatusChangedAt.Should().Be(initialStatusChangedAt);
    }

    #endregion

    #region GetAllowedNextStatuses Tests

    [Fact]
    public void GetAllowedNextStatuses_FromApplication_ShouldReturnRelocationAndArchived()
    {
        // Arrange
        var student = Student.CreateFromInvitation("test@example.com", "John", "Doe", 1);

        // Act
        var result = student.GetAllowedNextStatuses();

        // Assert
        result.Should().BeEquivalentTo([StudentStatus.Relocation, StudentStatus.Archived]);
    }

    [Fact]
    public void GetAllowedNextStatuses_FromRelocation_ShouldReturnLegalizationAndArchived()
    {
        // Arrange
        var student = CreateStudentWithStatus(StudentStatus.Relocation);

        // Act
        var result = student.GetAllowedNextStatuses();

        // Assert
        result.Should().BeEquivalentTo([StudentStatus.Legalization, StudentStatus.Archived]);
    }

    [Fact]
    public void GetAllowedNextStatuses_FromLegalization_ShouldReturnArchived()
    {
        // Arrange
        var student = CreateStudentWithStatus(StudentStatus.Legalization);

        // Act
        var result = student.GetAllowedNextStatuses();

        // Assert
        result.Should().BeEquivalentTo([StudentStatus.Archived]);
    }

    [Fact]
    public void GetAllowedNextStatuses_FromArchived_ShouldReturnEmpty()
    {
        // Arrange
        var student = CreateStudentWithStatus(StudentStatus.Archived);

        // Act
        var result = student.GetAllowedNextStatuses();

        // Assert
        result.Should().BeEmpty();
    }

    #endregion

    #region Helper Methods

    private static Student CreateStudentWithStatus(StudentStatus status)
    {
        var student = Student.CreateFromInvitation("test@example.com", "John", "Doe", 1);
        
        // Transition through states to reach the target status
        if (status >= StudentStatus.Relocation)
            student.ChangeStatus(StudentStatus.Relocation);
        if (status >= StudentStatus.Legalization)
            student.ChangeStatus(StudentStatus.Legalization);
        if (status == StudentStatus.Archived)
            student.ChangeStatus(StudentStatus.Archived);
        
        return student;
    }

    #endregion
}
