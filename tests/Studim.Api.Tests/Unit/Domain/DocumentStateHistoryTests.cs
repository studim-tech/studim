using Studim.Api.Domain;

namespace Studim.Api.Tests.Unit.Domain;

public class DocumentStateHistoryTests
{
    #region Create Tests

    [Fact]
    public void Create_WithValidData_ShouldCreateDocumentStateHistory()
    {
        // Act
        var history = DocumentStateHistory.Create(
            documentId: 1,
            fromState: DocumentState.Pending,
            toState: DocumentState.Uploaded);

        // Assert
        history.DocumentId.Should().Be(1);
        history.FromState.Should().Be(DocumentState.Pending);
        history.ToState.Should().Be(DocumentState.Uploaded);
        history.CreatedAt.Should().BeCloseTo(DateTime.UtcNow, TimeSpan.FromSeconds(1));
    }

    [Theory]
    [InlineData(DocumentState.Pending, DocumentState.Uploaded)]
    [InlineData(DocumentState.Uploaded, DocumentState.Sent)]
    [InlineData(DocumentState.Uploaded, DocumentState.Approved)]
    [InlineData(DocumentState.Uploaded, DocumentState.Rejected)]
    [InlineData(DocumentState.Sent, DocumentState.Received)]
    [InlineData(DocumentState.Received, DocumentState.Approved)]
    [InlineData(DocumentState.Received, DocumentState.Rejected)]
    [InlineData(DocumentState.Rejected, DocumentState.Uploaded)]
    public void Create_WithDifferentStateTransitions_ShouldSetCorrectStates(
        DocumentState fromState,
        DocumentState toState)
    {
        // Act
        var history = DocumentStateHistory.Create(
            documentId: 1,
            fromState: fromState,
            toState: toState);

        // Assert
        history.FromState.Should().Be(fromState);
        history.ToState.Should().Be(toState);
    }

    [Fact]
    public void Create_ShouldSetCreatedAtToCurrentTime()
    {
        // Arrange
        var beforeCreate = DateTime.UtcNow;

        // Act
        var history = DocumentStateHistory.Create(
            documentId: 1,
            fromState: DocumentState.Pending,
            toState: DocumentState.Uploaded);

        var afterCreate = DateTime.UtcNow;

        // Assert
        history.CreatedAt.Should().BeOnOrAfter(beforeCreate);
        history.CreatedAt.Should().BeOnOrBefore(afterCreate);
    }

    [Fact]
    public void Create_WithDifferentDocumentIds_ShouldSetCorrectDocumentId()
    {
        // Act
        var history1 = DocumentStateHistory.Create(documentId: 1, fromState: DocumentState.Pending, toState: DocumentState.Uploaded);
        var history2 = DocumentStateHistory.Create(documentId: 999, fromState: DocumentState.Uploaded, toState: DocumentState.Approved);

        // Assert
        history1.DocumentId.Should().Be(1);
        history2.DocumentId.Should().Be(999);
    }

    #endregion
}
