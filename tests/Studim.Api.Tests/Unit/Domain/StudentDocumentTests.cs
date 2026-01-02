using Studim.Api.Domain;

namespace Studim.Api.Tests.Unit.Domain;

public class StudentDocumentTests
{
    #region Create Tests

    [Fact]
    public void Create_WithValidData_ShouldCreateStudentDocument()
    {
        // Act
        var document = StudentDocument.Create(studentId: 1, requirementId: 2);

        // Assert
        document.StudentId.Should().Be(1);
        document.DocumentRequirementId.Should().Be(2);
        document.State.Should().Be(DocumentState.Pending);
        document.CreatedAt.Should().BeCloseTo(DateTime.UtcNow, TimeSpan.FromSeconds(1));
        document.UpdatedAt.Should().BeNull();
        document.StateChangedAt.Should().BeNull();
    }

    [Fact]
    public void Create_ShouldInitializeEmptyBlobsCollection()
    {
        // Act
        var document = StudentDocument.Create(studentId: 1, requirementId: 1);

        // Assert
        document.Blobs.Should().NotBeNull();
        document.Blobs.Should().BeEmpty();
    }

    #endregion

    #region AddBlob Tests

    [Fact]
    public void AddBlob_WhenPending_ShouldAddBlobAndTransitionToUploaded()
    {
        // Arrange
        var document = StudentDocument.Create(studentId: 1, requirementId: 1);

        // Act
        document.AddBlob("file.pdf", "application/pdf", 1024, "path/file.pdf");

        // Assert
        document.Blobs.Should().HaveCount(1);
        document.State.Should().Be(DocumentState.Uploaded);
        document.StateChangedAt.Should().NotBeNull();
        document.UpdatedAt.Should().NotBeNull();
    }

    [Fact]
    public void AddBlob_WhenAlreadyUploaded_ShouldAddBlobWithoutChangingState()
    {
        // Arrange
        var document = StudentDocument.Create(studentId: 1, requirementId: 1);
        document.AddBlob("first.pdf", "application/pdf", 1024, "path/first.pdf");
        var stateChangedAt = document.StateChangedAt;

        // Act
        document.AddBlob("second.pdf", "application/pdf", 2048, "path/second.pdf");

        // Assert
        document.Blobs.Should().HaveCount(2);
        document.State.Should().Be(DocumentState.Uploaded);
        document.StateChangedAt.Should().Be(stateChangedAt); // Unchanged
    }

    [Fact]
    public void AddBlob_ShouldCreateBlobWithCorrectData()
    {
        // Arrange
        var document = StudentDocument.Create(studentId: 1, requirementId: 1);

        // Act
        document.AddBlob("passport.pdf", "application/pdf", 5000, "students/1/passport.pdf");

        // Assert
        var blob = document.Blobs.First();
        blob.FileName.Should().Be("passport.pdf");
        blob.ContentType.Should().Be("application/pdf");
        blob.SizeInBytes.Should().Be(5000);
        blob.BlobUri.Should().Be("students/1/passport.pdf");
    }

    #endregion

    #region ChangeState Tests

    [Fact]
    public void ChangeState_FromPendingToUploaded_ShouldSucceed()
    {
        // Arrange
        var document = StudentDocument.Create(studentId: 1, requirementId: 1);

        // Act
        var result = document.ChangeState(DocumentState.Uploaded);

        // Assert
        result.Should().BeTrue();
        document.State.Should().Be(DocumentState.Uploaded);
        document.StateChangedAt.Should().NotBeNull();
    }

    [Fact]
    public void ChangeState_FromUploadedToSent_ShouldSucceed()
    {
        // Arrange
        var document = StudentDocument.Create(studentId: 1, requirementId: 1);
        document.ChangeState(DocumentState.Uploaded);

        // Act
        var result = document.ChangeState(DocumentState.Sent);

        // Assert
        result.Should().BeTrue();
        document.State.Should().Be(DocumentState.Sent);
    }

    [Fact]
    public void ChangeState_FromUploadedToApproved_ShouldSucceed()
    {
        // Arrange
        var document = StudentDocument.Create(studentId: 1, requirementId: 1);
        document.ChangeState(DocumentState.Uploaded);

        // Act
        var result = document.ChangeState(DocumentState.Approved);

        // Assert
        result.Should().BeTrue();
        document.State.Should().Be(DocumentState.Approved);
    }

    [Fact]
    public void ChangeState_FromUploadedToRejected_ShouldSucceed()
    {
        // Arrange
        var document = StudentDocument.Create(studentId: 1, requirementId: 1);
        document.ChangeState(DocumentState.Uploaded);

        // Act
        var result = document.ChangeState(DocumentState.Rejected);

        // Assert
        result.Should().BeTrue();
        document.State.Should().Be(DocumentState.Rejected);
    }

    [Fact]
    public void ChangeState_FromSentToReceived_ShouldSucceed()
    {
        // Arrange
        var document = StudentDocument.Create(studentId: 1, requirementId: 1);
        document.ChangeState(DocumentState.Uploaded);
        document.ChangeState(DocumentState.Sent);

        // Act
        var result = document.ChangeState(DocumentState.Received);

        // Assert
        result.Should().BeTrue();
        document.State.Should().Be(DocumentState.Received);
    }

    [Fact]
    public void ChangeState_FromReceivedToApproved_ShouldSucceed()
    {
        // Arrange
        var document = StudentDocument.Create(studentId: 1, requirementId: 1);
        document.ChangeState(DocumentState.Uploaded);
        document.ChangeState(DocumentState.Sent);
        document.ChangeState(DocumentState.Received);

        // Act
        var result = document.ChangeState(DocumentState.Approved);

        // Assert
        result.Should().BeTrue();
        document.State.Should().Be(DocumentState.Approved);
    }

    [Fact]
    public void ChangeState_FromRejectedToUploaded_ShouldSucceed()
    {
        // Arrange - Allows resubmission after rejection
        var document = StudentDocument.Create(studentId: 1, requirementId: 1);
        document.ChangeState(DocumentState.Uploaded);
        document.ChangeState(DocumentState.Rejected);

        // Act
        var result = document.ChangeState(DocumentState.Uploaded);

        // Assert
        result.Should().BeTrue();
        document.State.Should().Be(DocumentState.Uploaded);
    }

    [Fact]
    public void ChangeState_FromPendingToApproved_ShouldFail()
    {
        // Arrange
        var document = StudentDocument.Create(studentId: 1, requirementId: 1);

        // Act
        var result = document.ChangeState(DocumentState.Approved);

        // Assert
        result.Should().BeFalse();
        document.State.Should().Be(DocumentState.Pending);
    }

    [Fact]
    public void ChangeState_FromApprovedToAny_ShouldFail()
    {
        // Arrange - Approved is a final state
        var document = StudentDocument.Create(studentId: 1, requirementId: 1);
        document.ChangeState(DocumentState.Uploaded);
        document.ChangeState(DocumentState.Approved);

        // Act
        var result = document.ChangeState(DocumentState.Rejected);

        // Assert
        result.Should().BeFalse();
        document.State.Should().Be(DocumentState.Approved);
    }

    [Fact]
    public void ChangeState_FromPendingToSent_ShouldFail()
    {
        // Arrange
        var document = StudentDocument.Create(studentId: 1, requirementId: 1);

        // Act
        var result = document.ChangeState(DocumentState.Sent);

        // Assert
        result.Should().BeFalse();
        document.State.Should().Be(DocumentState.Pending);
    }

    [Fact]
    public void ChangeState_ShouldSetUpdatedAt()
    {
        // Arrange
        var document = StudentDocument.Create(studentId: 1, requirementId: 1);

        // Act
        document.ChangeState(DocumentState.Uploaded);

        // Assert
        document.UpdatedAt.Should().NotBeNull();
        document.UpdatedAt.Should().BeCloseTo(DateTime.UtcNow, TimeSpan.FromSeconds(1));
    }

    #endregion

    #region GetAllowedNextStates Tests

    [Fact]
    public void GetAllowedNextStates_WhenPending_ShouldReturnUploaded()
    {
        // Arrange
        var document = StudentDocument.Create(studentId: 1, requirementId: 1);

        // Act
        var allowedStates = document.GetAllowedNextStates();

        // Assert
        allowedStates.Should().ContainSingle()
            .Which.Should().Be(DocumentState.Uploaded);
    }

    [Fact]
    public void GetAllowedNextStates_WhenUploaded_ShouldReturnMultipleStates()
    {
        // Arrange
        var document = StudentDocument.Create(studentId: 1, requirementId: 1);
        document.ChangeState(DocumentState.Uploaded);

        // Act
        var allowedStates = document.GetAllowedNextStates();

        // Assert
        allowedStates.Should().Contain([
            DocumentState.Sent,
            DocumentState.Approved,
            DocumentState.Rejected
        ]);
    }

    [Fact]
    public void GetAllowedNextStates_WhenSent_ShouldReturnReceived()
    {
        // Arrange
        var document = StudentDocument.Create(studentId: 1, requirementId: 1);
        document.ChangeState(DocumentState.Uploaded);
        document.ChangeState(DocumentState.Sent);

        // Act
        var allowedStates = document.GetAllowedNextStates();

        // Assert
        allowedStates.Should().ContainSingle()
            .Which.Should().Be(DocumentState.Received);
    }

    [Fact]
    public void GetAllowedNextStates_WhenReceived_ShouldReturnApprovedOrRejected()
    {
        // Arrange
        var document = StudentDocument.Create(studentId: 1, requirementId: 1);
        document.ChangeState(DocumentState.Uploaded);
        document.ChangeState(DocumentState.Sent);
        document.ChangeState(DocumentState.Received);

        // Act
        var allowedStates = document.GetAllowedNextStates();

        // Assert
        allowedStates.Should().Contain([
            DocumentState.Approved,
            DocumentState.Rejected
        ]);
    }

    [Fact]
    public void GetAllowedNextStates_WhenApproved_ShouldReturnEmpty()
    {
        // Arrange
        var document = StudentDocument.Create(studentId: 1, requirementId: 1);
        document.ChangeState(DocumentState.Uploaded);
        document.ChangeState(DocumentState.Approved);

        // Act
        var allowedStates = document.GetAllowedNextStates();

        // Assert
        allowedStates.Should().BeEmpty();
    }

    [Fact]
    public void GetAllowedNextStates_WhenRejected_ShouldReturnUploaded()
    {
        // Arrange
        var document = StudentDocument.Create(studentId: 1, requirementId: 1);
        document.ChangeState(DocumentState.Uploaded);
        document.ChangeState(DocumentState.Rejected);

        // Act
        var allowedStates = document.GetAllowedNextStates();

        // Assert
        allowedStates.Should().ContainSingle()
            .Which.Should().Be(DocumentState.Uploaded);
    }

    #endregion

    #region StateHistory Tests

    [Fact]
    public void Create_ShouldInitializeEmptyStateHistoryCollection()
    {
        // Act
        var document = StudentDocument.Create(studentId: 1, requirementId: 1);

        // Assert
        document.StateHistory.Should().NotBeNull();
        document.StateHistory.Should().BeEmpty();
    }

    [Fact]
    public void ChangeState_WhenSuccessful_ShouldAddStateHistoryEntry()
    {
        // Arrange
        var document = StudentDocument.Create(studentId: 1, requirementId: 1);

        // Act
        document.ChangeState(DocumentState.Uploaded);

        // Assert
        document.StateHistory.Should().HaveCount(1);
    }

    [Fact]
    public void ChangeState_WhenSuccessful_ShouldRecordCorrectFromAndToStates()
    {
        // Arrange
        var document = StudentDocument.Create(studentId: 1, requirementId: 1);

        // Act
        document.ChangeState(DocumentState.Uploaded);

        // Assert
        var historyEntry = document.StateHistory.First();
        historyEntry.FromState.Should().Be(DocumentState.Pending);
        historyEntry.ToState.Should().Be(DocumentState.Uploaded);
    }

    [Fact]
    public void ChangeState_WhenFailed_ShouldNotAddStateHistoryEntry()
    {
        // Arrange
        var document = StudentDocument.Create(studentId: 1, requirementId: 1);

        // Act - Invalid transition from Pending to Approved
        document.ChangeState(DocumentState.Approved);

        // Assert
        document.StateHistory.Should().BeEmpty();
    }

    [Fact]
    public void ChangeState_MultipleTransitions_ShouldTrackAllStateChanges()
    {
        // Arrange
        var document = StudentDocument.Create(studentId: 1, requirementId: 1);

        // Act
        document.ChangeState(DocumentState.Uploaded);
        document.ChangeState(DocumentState.Sent);
        document.ChangeState(DocumentState.Received);
        document.ChangeState(DocumentState.Approved);

        // Assert
        document.StateHistory.Should().HaveCount(4);
    }

    [Fact]
    public void ChangeState_MultipleTransitions_ShouldRecordCorrectSequence()
    {
        // Arrange
        var document = StudentDocument.Create(studentId: 1, requirementId: 1);

        // Act
        document.ChangeState(DocumentState.Uploaded);
        document.ChangeState(DocumentState.Sent);
        document.ChangeState(DocumentState.Received);
        document.ChangeState(DocumentState.Approved);

        // Assert
        var history = document.StateHistory.ToList();
        
        history[0].FromState.Should().Be(DocumentState.Pending);
        history[0].ToState.Should().Be(DocumentState.Uploaded);
        
        history[1].FromState.Should().Be(DocumentState.Uploaded);
        history[1].ToState.Should().Be(DocumentState.Sent);
        
        history[2].FromState.Should().Be(DocumentState.Sent);
        history[2].ToState.Should().Be(DocumentState.Received);
        
        history[3].FromState.Should().Be(DocumentState.Received);
        history[3].ToState.Should().Be(DocumentState.Approved);
    }

    [Fact]
    public void ChangeState_WithRejectionAndResubmission_ShouldTrackFullHistory()
    {
        // Arrange
        var document = StudentDocument.Create(studentId: 1, requirementId: 1);

        // Act - First submission rejected, then resubmitted
        document.ChangeState(DocumentState.Uploaded);
        document.ChangeState(DocumentState.Rejected);
        document.ChangeState(DocumentState.Uploaded);
        document.ChangeState(DocumentState.Approved);

        // Assert
        document.StateHistory.Should().HaveCount(4);
        
        var history = document.StateHistory.ToList();
        
        history[0].FromState.Should().Be(DocumentState.Pending);
        history[0].ToState.Should().Be(DocumentState.Uploaded);
        
        history[1].FromState.Should().Be(DocumentState.Uploaded);
        history[1].ToState.Should().Be(DocumentState.Rejected);
        
        history[2].FromState.Should().Be(DocumentState.Rejected);
        history[2].ToState.Should().Be(DocumentState.Uploaded);
        
        history[3].FromState.Should().Be(DocumentState.Uploaded);
        history[3].ToState.Should().Be(DocumentState.Approved);
    }

    [Fact]
    public void ChangeState_StateHistoryEntry_ShouldHaveCorrectDocumentId()
    {
        // Arrange
        var document = StudentDocument.Create(studentId: 1, requirementId: 1);
        // Simulate setting ID (normally done by EF)
        typeof(StudentDocument).GetProperty("Id")!.SetValue(document, 42);

        // Act
        document.ChangeState(DocumentState.Uploaded);

        // Assert
        var historyEntry = document.StateHistory.First();
        historyEntry.DocumentId.Should().Be(42);
    }

    [Fact]
    public void ChangeState_StateHistoryEntry_ShouldSetCreatedAtToCurrentTime()
    {
        // Arrange
        var document = StudentDocument.Create(studentId: 1, requirementId: 1);

        // Act
        document.ChangeState(DocumentState.Uploaded);

        // Assert
        var historyEntry = document.StateHistory.First();
        historyEntry.CreatedAt.Should().BeCloseTo(DateTime.UtcNow, TimeSpan.FromSeconds(1));
    }

    #endregion
}
