using Microsoft.EntityFrameworkCore;
using Studim.Api.Common;
using Studim.Api.Domain;
using Studim.Api.Infrastructure;
using FluentValidation;
using FluentValidation.Results;
using Studim.Api.Features.Invitation.CreateInvitation;

namespace Studim.Api.Tests.Unit.Handlers;

public class CreateInvitationHandlerTests : IDisposable
{
    private readonly AppDbContext _dbContext;
    private readonly Mock<IValidator<CreateInvitationRequest>> _validatorMock;
    private readonly CreateInvitationHandler _handler;

    public CreateInvitationHandlerTests()
    {
        var options = new DbContextOptionsBuilder<AppDbContext>()
            .UseInMemoryDatabase(databaseName: Guid.NewGuid().ToString())
            .Options;

        _dbContext = new AppDbContext(options);
        _validatorMock = new Mock<IValidator<CreateInvitationRequest>>();
        _handler = new CreateInvitationHandler(_validatorMock.Object, _dbContext);

        // Default: validation passes
        _validatorMock
            .Setup(v => v.ValidateAsync(It.IsAny<CreateInvitationRequest>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(new ValidationResult());
    }

    public void Dispose()
    {
        _dbContext.Database.EnsureDeleted();
        _dbContext.Dispose();
    }

    #region Success Scenarios

    [Fact]
    public async Task HandleAsync_WithValidEmail_ShouldCreateInvitation()
    {
        // Arrange
        var request = new CreateInvitationRequest("test@example.com");

        // Act
        var result = await _handler.HandleAsync(request);

        // Assert
        result.IsSuccess.Should().BeTrue();
        result.Value.Email.Should().Be("test@example.com");
        result.Value.Token.Should().NotBeNullOrEmpty();
        result.Value.ExpiresAt.Should().BeAfter(DateTime.UtcNow);
    }

    [Fact]
    public async Task HandleAsync_WithValidEmail_ShouldPersistToDatabase()
    {
        // Arrange
        var request = new CreateInvitationRequest("test@example.com");

        // Act
        await _handler.HandleAsync(request);

        // Assert
        var invitation = await _dbContext.Invitations.FirstOrDefaultAsync();
        invitation.Should().NotBeNull();
        invitation!.Email.Should().Be("test@example.com");
        invitation.Status.Should().Be(InvitationStatus.Pending);
    }

    [Fact]
    public async Task HandleAsync_ShouldGenerateUniqueToken()
    {
        // Arrange
        var request1 = new CreateInvitationRequest("test1@example.com");
        var request2 = new CreateInvitationRequest("test2@example.com");

        // Act
        var result1 = await _handler.HandleAsync(request1);
        var result2 = await _handler.HandleAsync(request2);

        // Assert
        result1.Value.Token.Should().NotBe(result2.Value.Token);
    }

    [Fact]
    public async Task HandleAsync_WithUpperCaseEmail_ShouldNormalizeToLowerCase()
    {
        // Arrange
        var request = new CreateInvitationRequest("TEST@EXAMPLE.COM");

        // Act
        var result = await _handler.HandleAsync(request);

        // Assert
        result.Value.Email.Should().Be("test@example.com");
    }

    #endregion

    #region Validation Failure Scenarios

    [Fact]
    public async Task HandleAsync_WithInvalidRequest_ShouldReturnValidationError()
    {
        // Arrange
        var validationFailure = new ValidationFailure("Email", "Email is required.");
        _validatorMock
            .Setup(v => v.ValidateAsync(It.IsAny<CreateInvitationRequest>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(new ValidationResult(new[] { validationFailure }));

        var request = new CreateInvitationRequest("");

        // Act
        var result = await _handler.HandleAsync(request);

        // Assert
        result.IsFailure.Should().BeTrue();
        result.Error.Code.Should().Be("Validation");
    }

    #endregion

    #region Conflict Scenarios

    [Fact]
    public async Task HandleAsync_WithExistingPendingInvitation_ShouldReturnConflictError()
    {
        // Arrange
        var existingInvitation = Invitation.Create("test@example.com", "existing-token");
        _dbContext.Invitations.Add(existingInvitation);
        await _dbContext.SaveChangesAsync();

        var request = new CreateInvitationRequest("test@example.com");

        // Act
        var result = await _handler.HandleAsync(request);

        // Assert
        result.IsFailure.Should().BeTrue();
        result.Error.Code.Should().Be("Conflict");
        result.Error.Description.Should().Contain("pending invitation");
    }

    [Fact]
    public async Task HandleAsync_WithCompletedInvitation_ShouldAllowNewInvitation()
    {
        // Arrange - completed invitation should not block new invitation
        var completedInvitation = Invitation.Create("test@example.com", "completed-token");
        completedInvitation.Complete();
        _dbContext.Invitations.Add(completedInvitation);
        await _dbContext.SaveChangesAsync();

        // But if student exists, it should still fail
        var student = Student.CreateFromInvitation("test@example.com", "John", "Doe", completedInvitation.Id);
        _dbContext.Students.Add(student);
        await _dbContext.SaveChangesAsync();

        var request = new CreateInvitationRequest("test@example.com");

        // Act
        var result = await _handler.HandleAsync(request);

        // Assert
        result.IsFailure.Should().BeTrue();
        result.Error.Description.Should().Contain("already registered");
    }

    [Fact]
    public async Task HandleAsync_WithExistingStudent_ShouldReturnConflictError()
    {
        // Arrange
        var invitation = Invitation.Create("test@example.com", "token");
        invitation.Complete();
        _dbContext.Invitations.Add(invitation);
        await _dbContext.SaveChangesAsync();

        var student = Student.CreateFromInvitation("test@example.com", "John", "Doe", invitation.Id);
        _dbContext.Students.Add(student);
        await _dbContext.SaveChangesAsync();

        var request = new CreateInvitationRequest("test@example.com");

        // Act
        var result = await _handler.HandleAsync(request);

        // Assert
        result.IsFailure.Should().BeTrue();
        result.Error.Code.Should().Be("Conflict");
        result.Error.Description.Should().Contain("already registered");
    }

    #endregion
}
