using Studim.Api.Domain;

namespace Studim.Api.Tests.Unit.Domain;

public class DocumentBlobTests
{
    #region Create Tests

    [Fact]
    public void Create_WithValidData_ShouldCreateDocumentBlob()
    {
        // Act
        var blob = DocumentBlob.Create(
            studentDocumentId: 1,
            fileName: "passport.pdf",
            contentType: "application/pdf",
            sizeInBytes: 1024,
            blobUri: "students/1/documents/passport.pdf");

        // Assert
        blob.StudentDocumentId.Should().Be(1);
        blob.FileName.Should().Be("passport.pdf");
        blob.ContentType.Should().Be("application/pdf");
        blob.SizeInBytes.Should().Be(1024);
        blob.BlobUri.Should().Be("students/1/documents/passport.pdf");
        blob.UploadedAt.Should().BeCloseTo(DateTime.UtcNow, TimeSpan.FromSeconds(1));
    }

    [Fact]
    public void Create_ShouldTrimFileName()
    {
        // Act
        var blob = DocumentBlob.Create(
            studentDocumentId: 1,
            fileName: "  document.pdf  ",
            contentType: "application/pdf",
            sizeInBytes: 512,
            blobUri: "path/to/file");

        // Assert
        blob.FileName.Should().Be("document.pdf");
    }

    [Theory]
    [InlineData("application/pdf")]
    [InlineData("image/jpeg")]
    [InlineData("image/png")]
    [InlineData("application/msword")]
    [InlineData("application/vnd.openxmlformats-officedocument.wordprocessingml.document")]
    public void Create_WithDifferentContentTypes_ShouldSetCorrectContentType(string contentType)
    {
        // Act
        var blob = DocumentBlob.Create(
            studentDocumentId: 1,
            fileName: "file",
            contentType: contentType,
            sizeInBytes: 100,
            blobUri: "path");

        // Assert
        blob.ContentType.Should().Be(contentType);
    }

    [Fact]
    public void Create_WithZeroSize_ShouldHaveZeroSize()
    {
        // Act
        var blob = DocumentBlob.Create(
            studentDocumentId: 1,
            fileName: "empty.txt",
            contentType: "text/plain",
            sizeInBytes: 0,
            blobUri: "path/empty.txt");

        // Assert
        blob.SizeInBytes.Should().Be(0);
    }

    [Fact]
    public void Create_WithLargeSize_ShouldHandleLargeFiles()
    {
        // Arrange - 1GB file
        const long oneGigabyte = 1024L * 1024 * 1024;

        // Act
        var blob = DocumentBlob.Create(
            studentDocumentId: 1,
            fileName: "large-file.zip",
            contentType: "application/zip",
            sizeInBytes: oneGigabyte,
            blobUri: "path/large.zip");

        // Assert
        blob.SizeInBytes.Should().Be(oneGigabyte);
    }

    #endregion
}
