using Microsoft.EntityFrameworkCore;
using Studim.Api.Common;
using Studim.Api.Domain;
using Studim.Api.Infrastructure;
using FluentValidation;
using FluentValidation.Results;
using Studim.Api.Features.Student.CreateStudent;

namespace Studim.Api.Tests.Unit.Handlers;

public class CreateStudentHandlerTests : IDisposable
{
    private readonly AppDbContext _dbContext;
    private readonly Mock<IValidator<CreateStudentRequest>> _validatorMock;
    private readonly CreateStudentHandler _handler;

    public CreateStudentHandlerTests()
    {
        var options = new DbContextOptionsBuilder<AppDbContext>()
            .UseInMemoryDatabase(databaseName: Guid.NewGuid().ToString())
            .Options;

        _dbContext = new AppDbContext(options);
        _validatorMock = new Mock<IValidator<CreateStudentRequest>>();
        _handler = new CreateStudentHandler(_validatorMock.Object, _dbContext);

        // Default: validation passes
        _validatorMock
            .Setup(v => v.ValidateAsync(It.IsAny<CreateStudentRequest>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(new ValidationResult());
    }

    public void Dispose()
    {
        _dbContext.Database.EnsureDeleted();
        _dbContext.Dispose();
    }

    #region Success Scenarios

    [Fact]
    public async Task HandleAsync_WithValidTokenAndRequest_ShouldCreateStudent()
    {
        // Arrange
        var invitation = Invitation.Create("test@example.com", "valid-token");
        _dbContext.Invitations.Add(invitation);
        await _dbContext.SaveChangesAsync();

        var request = new CreateStudentRequest("test@example.com", "John", "Doe");

        // Act
        var result = await _handler.HandleAsync("valid-token", request);

        // Assert
        result.IsSuccess.Should().BeTrue();
        result.Value.Email.Should().Be("test@example.com");
        result.Value.FirstName.Should().Be("John");
        result.Value.LastName.Should().Be("Doe");
    }

    [Fact]
    public async Task HandleAsync_WithValidToken_ShouldMarkInvitationAsCompleted()
    {
        // Arrange
        var invitation = Invitation.Create("test@example.com", "valid-token");
        _dbContext.Invitations.Add(invitation);
        await _dbContext.SaveChangesAsync();

        var request = new CreateStudentRequest("test@example.com", "John", "Doe");

        // Act
        await _handler.HandleAsync("valid-token", request);

        // Assert
        var updatedInvitation = await _dbContext.Invitations.FirstAsync();
        updatedInvitation.Status.Should().Be(InvitationStatus.Completed);
        updatedInvitation.IsCompleted.Should().BeTrue();
    }

    [Fact]
    public async Task HandleAsync_WithValidToken_ShouldPersistStudentToDatabase()
    {
        // Arrange
        var invitation = Invitation.Create("test@example.com", "valid-token");
        _dbContext.Invitations.Add(invitation);
        await _dbContext.SaveChangesAsync();

        var request = new CreateStudentRequest("test@example.com", "John", "Doe");

        // Act
        await _handler.HandleAsync("valid-token", request);

        // Assert
        var student = await _dbContext.Students.FirstOrDefaultAsync();
        student.Should().NotBeNull();
        student!.Email.Should().Be("test@example.com");
        student.InvitationId.Should().Be(invitation.Id);
    }

    #endregion

    #region Validation Failure Scenarios

    [Fact]
    public async Task HandleAsync_WithInvalidRequest_ShouldReturnValidationError()
    {
        // Arrange
        var validationFailure = new ValidationFailure("FirstName", "FirstName is required.");
        _validatorMock
            .Setup(v => v.ValidateAsync(It.IsAny<CreateStudentRequest>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(new ValidationResult(new[] { validationFailure }));

        var request = new CreateStudentRequest("test@example.com", "", "Doe");

        // Act
        var result = await _handler.HandleAsync("any-token", request);

        // Assert
        result.IsFailure.Should().BeTrue();
        result.Error.Code.Should().Be("Validation");
    }

    #endregion

    #region Token Error Scenarios

    [Fact]
    public async Task HandleAsync_WithNonExistentToken_ShouldReturnTokenNotFoundError()
    {
        // Arrange
        var request = new CreateStudentRequest("test@example.com", "John", "Doe");

        // Act
        var result = await _handler.HandleAsync("non-existent-token", request);

        // Assert
        result.IsFailure.Should().BeTrue();
        result.Error.Code.Should().Be("NotFound");
        result.Error.Description.Should().Contain("token");
    }

    [Fact]
    public async Task HandleAsync_WithAlreadyUsedToken_ShouldReturnTokenAlreadyUsedError()
    {
        // Arrange
        var invitation = Invitation.Create("test@example.com", "used-token");
        invitation.Complete(); // Mark as already used
        _dbContext.Invitations.Add(invitation);
        await _dbContext.SaveChangesAsync();

        var request = new CreateStudentRequest("test@example.com", "John", "Doe");

        // Act
        var result = await _handler.HandleAsync("used-token", request);

        // Assert
        result.IsFailure.Should().BeTrue();
        result.Error.Code.Should().Be("Validation");
        result.Error.Description.Should().Contain("completed");
    }

    [Fact]
    public async Task HandleAsync_WithExpiredToken_ShouldReturnTokenExpiredError()
    {
        // Arrange - create invitation with 0 days expiration (already expired)
        var invitation = Invitation.Create("test@example.com", "expired-token", -1);
        _dbContext.Invitations.Add(invitation);
        await _dbContext.SaveChangesAsync();

        var request = new CreateStudentRequest("test@example.com", "John", "Doe");

        // Act
        var result = await _handler.HandleAsync("expired-token", request);

        // Assert
        result.IsFailure.Should().BeTrue();
        result.Error.Code.Should().Be("Validation");
        result.Error.Description.Should().Contain("expired");
    }

    #endregion
}
