using Studim.Api.Domain;

namespace Studim.Api.Tests.Unit.Domain;

public class DocumentTypeTests
{
    #region Create Tests

    [Fact]
    public void Create_WithValidData_ShouldCreateDocumentType()
    {
        // Act
        var documentType = DocumentType.Create("Passport", "PASSPORT", "Identity document");

        // Assert
        documentType.Name.Should().Be("Passport");
        documentType.Code.Should().Be("PASSPORT");
        documentType.Description.Should().Be("Identity document");
        documentType.CreatedAt.Should().BeCloseTo(DateTime.UtcNow, TimeSpan.FromSeconds(1));
        documentType.UpdatedAt.Should().BeNull();
    }

    [Fact]
    public void Create_ShouldTrimName()
    {
        // Act
        var documentType = DocumentType.Create("  Passport  ", "CODE", null);

        // Assert
        documentType.Name.Should().Be("Passport");
    }

    [Fact]
    public void Create_ShouldTrimAndUppercaseCode()
    {
        // Act
        var documentType = DocumentType.Create("Name", "  passport  ", null);

        // Assert
        documentType.Code.Should().Be("PASSPORT");
    }

    [Fact]
    public void Create_ShouldTrimDescription()
    {
        // Act
        var documentType = DocumentType.Create("Name", "CODE", "  Description  ");

        // Assert
        documentType.Description.Should().Be("Description");
    }

    [Fact]
    public void Create_WithNullDescription_ShouldHaveNullDescription()
    {
        // Act
        var documentType = DocumentType.Create("Name", "CODE", null);

        // Assert
        documentType.Description.Should().BeNull();
    }

    #endregion

    #region Update Tests

    [Fact]
    public void Update_WithValidData_ShouldUpdateNameAndDescription()
    {
        // Arrange
        var documentType = DocumentType.Create("Old Name", "CODE", "Old Description");

        // Act
        documentType.Update("New Name", "New Description");

        // Assert
        documentType.Name.Should().Be("New Name");
        documentType.Description.Should().Be("New Description");
        documentType.UpdatedAt.Should().NotBeNull();
        documentType.UpdatedAt.Should().BeCloseTo(DateTime.UtcNow, TimeSpan.FromSeconds(1));
    }

    [Fact]
    public void Update_ShouldTrimValues()
    {
        // Arrange
        var documentType = DocumentType.Create("Name", "CODE", null);

        // Act
        documentType.Update("  New Name  ", "  New Desc  ");

        // Assert
        documentType.Name.Should().Be("New Name");
        documentType.Description.Should().Be("New Desc");
    }

    [Fact]
    public void Update_WithNullDescription_ShouldSetDescriptionToNull()
    {
        // Arrange
        var documentType = DocumentType.Create("Name", "CODE", "Description");

        // Act
        documentType.Update("New Name", null);

        // Assert
        documentType.Description.Should().BeNull();
    }

    [Fact]
    public void Update_ShouldNotChangeCode()
    {
        // Arrange
        var documentType = DocumentType.Create("Name", "ORIGINAL", null);

        // Act
        documentType.Update("New Name", null);

        // Assert
        documentType.Code.Should().Be("ORIGINAL");
    }

    [Fact]
    public void Update_ShouldNotChangeCreatedAt()
    {
        // Arrange
        var documentType = DocumentType.Create("Name", "CODE", null);
        var originalCreatedAt = documentType.CreatedAt;

        // Act
        documentType.Update("New Name", null);

        // Assert
        documentType.CreatedAt.Should().Be(originalCreatedAt);
    }

    #endregion
}
