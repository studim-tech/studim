using Microsoft.EntityFrameworkCore;
using Studim.Api.Common.Interfaces;
using Studim.Api.Domain;
using Studim.Api.Features.Document.DownloadDocument;
using Studim.Api.Infrastructure;

namespace Studim.Api.Tests.Unit.Handlers;

public class DownloadDocumentHandlerTests : IDisposable
{
    private readonly AppDbContext _dbContext;
    private readonly Mock<IFileStorage> _fileStorageMock;
    private readonly DownloadDocumentHandler _handler;

    public DownloadDocumentHandlerTests()
    {
        var options = new DbContextOptionsBuilder<AppDbContext>()
            .UseInMemoryDatabase(databaseName: Guid.NewGuid().ToString())
            .Options;

        _dbContext = new AppDbContext(options);
        _fileStorageMock = new Mock<IFileStorage>();
        _handler = new DownloadDocumentHandler(_fileStorageMock.Object, _dbContext);
    }

    public void Dispose()
    {
        _dbContext.Database.EnsureDeleted();
        _dbContext.Dispose();
    }

    private async Task<DocumentBlob> CreateTestBlobAsync()
    {
        var documentType = DocumentType.Create("Test Type", "TEST", null);
        _dbContext.DocumentTypes.Add(documentType);
        await _dbContext.SaveChangesAsync();

        var requirement = DocumentRequirement.Create(
            StudentStatus.Application,
            documentType.Id,
            isMandatory: true,
            isRequiredPhysicalCopy: false,
            deadline: null);
        _dbContext.DocumentRequirements.Add(requirement);
        await _dbContext.SaveChangesAsync();

        var invitation = Invitation.Create("test@test.com", "token123");
        _dbContext.Invitations.Add(invitation);
        await _dbContext.SaveChangesAsync();

        var student = Student.CreateFromInvitation("test@test.com", "John", "Doe", invitation.Id);
        _dbContext.Students.Add(student);
        await _dbContext.SaveChangesAsync();

        var document = StudentDocument.Create(student.Id, requirement.Id);
        _dbContext.StudentDocuments.Add(document);
        await _dbContext.SaveChangesAsync();

        var blob = DocumentBlob.Create(
            document.Id,
            "test-file.pdf",
            "application/pdf",
            1024,
            "blobs/test-file.pdf");
        _dbContext.DocumentBlobs.Add(blob);
        await _dbContext.SaveChangesAsync();

        return blob;
    }

    #region DownloadAsync Tests

    [Fact]
    public async Task DownloadAsync_WithValidBlobId_ShouldReturnFileStream()
    {
        // Arrange
        var blob = await CreateTestBlobAsync();
        var expectedStream = new MemoryStream([1, 2, 3, 4, 5]);

        _fileStorageMock
            .Setup(f => f.DownloadAsync(blob.BlobUri, It.IsAny<CancellationToken>()))
            .ReturnsAsync(expectedStream);

        // Act
        var result = await _handler.DownloadAsync(blob.Id, CancellationToken.None);

        // Assert
        result.IsSuccess.Should().BeTrue();
        result.Value.FileName.Should().Be("test-file.pdf");
        result.Value.ContentType.Should().Be("application/pdf");
        result.Value.SizeInBytes.Should().Be(1024);
        result.Value.Content.Should().BeSameAs(expectedStream);
    }

    [Fact]
    public async Task DownloadAsync_WithNonExistentBlobId_ShouldReturnNotFoundError()
    {
        // Act
        var result = await _handler.DownloadAsync(999, CancellationToken.None);

        // Assert
        result.IsFailure.Should().BeTrue();
        result.Error.Code.Should().Be("NotFound");
        result.Error.Description.Should().Contain("999");
    }

    [Fact]
    public async Task DownloadAsync_WhenFileNotFoundInStorage_ShouldReturnNotFoundError()
    {
        // Arrange
        var blob = await CreateTestBlobAsync();

        _fileStorageMock
            .Setup(f => f.DownloadAsync(blob.BlobUri, It.IsAny<CancellationToken>()))
            .ReturnsAsync((Stream?)null);

        // Act
        var result = await _handler.DownloadAsync(blob.Id, CancellationToken.None);

        // Assert
        result.IsFailure.Should().BeTrue();
        result.Error.Code.Should().Be("NotFound");
    }

    #endregion

    #region GetDownloadUrlAsync Tests

    [Fact]
    public async Task GetDownloadUrlAsync_WithValidBlobId_ShouldReturnPresignedUrl()
    {
        // Arrange
        var blob = await CreateTestBlobAsync();
        var expectedUrl = "https://minio.example.com/blobs/test-file.pdf?signature=abc123";

        _fileStorageMock
            .Setup(f => f.GetPresignedUrlAsync(blob.BlobUri, It.IsAny<TimeSpan>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(expectedUrl);

        // Act
        var result = await _handler.GetDownloadUrlAsync(blob.Id, null, CancellationToken.None);

        // Assert
        result.IsSuccess.Should().BeTrue();
        result.Value.Url.Should().Be(expectedUrl);
        result.Value.ExpiresAt.Should().BeCloseTo(DateTime.UtcNow.AddHours(1), TimeSpan.FromMinutes(1));
    }

    [Fact]
    public async Task GetDownloadUrlAsync_WithCustomExpiration_ShouldUseProvidedExpiration()
    {
        // Arrange
        var blob = await CreateTestBlobAsync();
        var customExpiration = TimeSpan.FromMinutes(30);

        _fileStorageMock
            .Setup(f => f.GetPresignedUrlAsync(blob.BlobUri, customExpiration, It.IsAny<CancellationToken>()))
            .ReturnsAsync("https://example.com/url");

        // Act
        var result = await _handler.GetDownloadUrlAsync(blob.Id, customExpiration, CancellationToken.None);

        // Assert
        result.IsSuccess.Should().BeTrue();
        result.Value.ExpiresAt.Should().BeCloseTo(DateTime.UtcNow.AddMinutes(30), TimeSpan.FromMinutes(1));

        _fileStorageMock.Verify(
            f => f.GetPresignedUrlAsync(blob.BlobUri, customExpiration, It.IsAny<CancellationToken>()),
            Times.Once);
    }

    [Fact]
    public async Task GetDownloadUrlAsync_WithNonExistentBlobId_ShouldReturnNotFoundError()
    {
        // Act
        var result = await _handler.GetDownloadUrlAsync(999, null, CancellationToken.None);

        // Assert
        result.IsFailure.Should().BeTrue();
        result.Error.Code.Should().Be("NotFound");
    }

    #endregion
}
