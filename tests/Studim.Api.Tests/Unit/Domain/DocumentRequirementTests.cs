using Studim.Api.Domain;

namespace Studim.Api.Tests.Unit.Domain;

public class DocumentRequirementTests
{
    #region Create Tests

    [Fact]
    public void Create_WithValidData_ShouldCreateDocumentRequirement()
    {
        // Act
        var requirement = DocumentRequirement.Create(
            StudentStatus.Application,
            documentTypeId: 1,
            isMandatory: true,
            isRequiredPhysicalCopy: false,
            deadline: DateOnly.FromDateTime(DateTime.UtcNow.AddMonths(1)));

        // Assert
        requirement.DocumentTypeId.Should().Be(1);
        requirement.RequiredForStatus.Should().Be(StudentStatus.Application);
        requirement.IsMandatory.Should().BeTrue();
        requirement.IsRequiredPhysicalCopy.Should().BeFalse();
        requirement.DeadlineAt.Should().NotBeNull();
        requirement.CreatedAt.Should().BeCloseTo(DateTime.UtcNow, TimeSpan.FromSeconds(1));
        requirement.UpdatedAt.Should().BeNull();
    }

    [Fact]
    public void Create_WithNullDeadline_ShouldHaveNullDeadline()
    {
        // Act
        var requirement = DocumentRequirement.Create(
            StudentStatus.Relocation,
            documentTypeId: 1,
            isMandatory: false,
            isRequiredPhysicalCopy: true,
            deadline: null);

        // Assert
        requirement.DeadlineAt.Should().BeNull();
    }

    [Theory]
    [InlineData(StudentStatus.Application)]
    [InlineData(StudentStatus.Relocation)]
    [InlineData(StudentStatus.Legalization)]
    [InlineData(StudentStatus.Completed)]
    public void Create_WithDifferentStatuses_ShouldSetCorrectStatus(StudentStatus status)
    {
        // Act
        var requirement = DocumentRequirement.Create(
            status,
            documentTypeId: 1,
            isMandatory: true,
            isRequiredPhysicalCopy: false,
            deadline: null);

        // Assert
        requirement.RequiredForStatus.Should().Be(status);
    }

    #endregion

    #region Update Tests

    [Fact]
    public void Update_WithValidData_ShouldUpdateAllFields()
    {
        // Arrange
        var requirement = DocumentRequirement.Create(
            StudentStatus.Application,
            documentTypeId: 1,
            isMandatory: false,
            isRequiredPhysicalCopy: false,
            deadline: null);

        var newDeadline = DateOnly.FromDateTime(DateTime.UtcNow.AddMonths(2));

        // Act
        requirement.Update(
            StudentStatus.Relocation,
            documentTypeId: 2,
            isMandatory: true,
            isRequiredPhysicalCopy: true,
            deadline: newDeadline);

        // Assert
        requirement.RequiredForStatus.Should().Be(StudentStatus.Relocation);
        requirement.DocumentTypeId.Should().Be(2);
        requirement.IsMandatory.Should().BeTrue();
        requirement.IsRequiredPhysicalCopy.Should().BeTrue();
        requirement.DeadlineAt.Should().Be(newDeadline);
        requirement.UpdatedAt.Should().NotBeNull();
        requirement.UpdatedAt.Should().BeCloseTo(DateTime.UtcNow, TimeSpan.FromSeconds(1));
    }

    [Fact]
    public void Update_ShouldNotChangeCreatedAt()
    {
        // Arrange
        var requirement = DocumentRequirement.Create(
            StudentStatus.Application,
            documentTypeId: 1,
            isMandatory: true,
            isRequiredPhysicalCopy: false,
            deadline: null);
        var originalCreatedAt = requirement.CreatedAt;

        // Act
        requirement.Update(
            StudentStatus.Relocation,
            documentTypeId: 2,
            isMandatory: false,
            isRequiredPhysicalCopy: true,
            deadline: null);

        // Assert
        requirement.CreatedAt.Should().Be(originalCreatedAt);
    }

    [Fact]
    public void Update_WithNullDeadline_ShouldClearDeadline()
    {
        // Arrange
        var requirement = DocumentRequirement.Create(
            StudentStatus.Application,
            documentTypeId: 1,
            isMandatory: true,
            isRequiredPhysicalCopy: false,
            deadline: DateOnly.FromDateTime(DateTime.UtcNow));

        // Act
        requirement.Update(
            StudentStatus.Application,
            documentTypeId: 1,
            isMandatory: true,
            isRequiredPhysicalCopy: false,
            deadline: null);

        // Assert
        requirement.DeadlineAt.Should().BeNull();
    }

    #endregion
}
