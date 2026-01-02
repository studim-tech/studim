using FluentValidation;
using FluentValidation.Results;
using Microsoft.EntityFrameworkCore;
using Moq;
using Studim.Api.Domain;
using Studim.Api.Features.Student.UpdateStatus;
using Studim.Api.Infrastructure;

namespace Studim.Api.Tests.Unit.Handlers;

public class UpdateStatusHandlerTests : IAsyncLifetime
{
    private readonly AppDbContext _dbContext;
    private readonly Mock<IValidator<UpdateStudentStatusRequest>> _validatorMock;
    private readonly UpdateStudentStatusHandler _handler;

    public UpdateStatusHandlerTests()
    {
        var options = new DbContextOptionsBuilder<AppDbContext>()
            .UseInMemoryDatabase(databaseName: Guid.NewGuid().ToString())
            .Options;

        _dbContext = new AppDbContext(options);
        _validatorMock = new Mock<IValidator<UpdateStudentStatusRequest>>();
        _validatorMock
            .Setup(v => v.ValidateAsync(It.IsAny<UpdateStudentStatusRequest>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(new ValidationResult());
        
        _handler = new UpdateStudentStatusHandler(_validatorMock.Object, _dbContext);
    }

    public Task InitializeAsync() => Task.CompletedTask;

    public async Task DisposeAsync()
    {
        await _dbContext.DisposeAsync();
    }

    #region HandleAvailableAsync Tests

    [Fact]
    public async Task HandleAsync_WithNonExistentStudent_ShouldReturnNotFoundError()
    {
        // Arrange
        var request = new UpdateStudentStatusRequest(StudentStatus.Relocation);

        // Act
        var result = await _handler.HandleAsync(999, request, CancellationToken.None);

        // Assert
        result.IsSuccess.Should().BeFalse();
        result.Error!.Code.Should().Be("NotFound");
    }

    [Fact]
    public async Task HandleAsync_WithValidTransition_ShouldUpdateStatus()
    {
        // Arrange
        var student = await CreateStudentAsync();
        var request = new UpdateStudentStatusRequest(StudentStatus.Relocation);

        // Act
        var result = await _handler.HandleAsync(student.Id, request, CancellationToken.None);

        // Assert
        result.IsSuccess.Should().BeTrue();
        result.Value!.PreviousStatus.Should().Be(StudentStatus.Application);
        result.Value.CurrentStatus.Should().Be(StudentStatus.Relocation);
    }

    [Fact]
    public async Task HandleAsync_WithInvalidTransition_ShouldReturnError()
    {
        // Arrange
        var student = await CreateStudentAsync();
        var request = new UpdateStudentStatusRequest(StudentStatus.Legalization); // Can't skip Relocation

        // Act
        var result = await _handler.HandleAsync(student.Id, request, CancellationToken.None);

        // Assert
        result.IsSuccess.Should().BeFalse();
        result.Error.Should().NotBeNull();
    }

    [Fact]
    public async Task HandleAsync_WithValidTransition_ShouldCreateHistoryRecord()
    {
        // Arrange
        var student = await CreateStudentAsync();
        var request = new UpdateStudentStatusRequest(StudentStatus.Relocation, "Moving to new location");

        // Act
        await _handler.HandleAsync(student.Id, request, CancellationToken.None);

        // Assert
        var history = await _dbContext.StudentStatusHistory
            .FirstOrDefaultAsync(h => h.StudentId == student.Id);
        
        history.Should().NotBeNull();
        history!.FromStatus.Should().Be(StudentStatus.Application);
        history.ToStatus.Should().Be(StudentStatus.Relocation);
    }

    [Fact]
    public async Task HandleAsync_WithValidTransition_ShouldReturnAllowedNextStatuses()
    {
        // Arrange
        var student = await CreateStudentAsync();
        var request = new UpdateStudentStatusRequest(StudentStatus.Relocation);

        // Act
        var result = await _handler.HandleAsync(student.Id, request, CancellationToken.None);

        // Assert
        result.IsSuccess.Should().BeTrue();
        result.Value!.AllowedNextStatuses.Should().BeEquivalentTo(
            new[] { StudentStatus.Legalization, StudentStatus.Completed });
    }

    [Fact]
    public async Task HandleAsync_WithValidationError_ShouldReturnValidationError()
    {
        // Arrange
        var student = await CreateStudentAsync();
        var request = new UpdateStudentStatusRequest((StudentStatus)999);
        
        _validatorMock
            .Setup(v => v.ValidateAsync(It.IsAny<UpdateStudentStatusRequest>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(new ValidationResult(new[] { new ValidationFailure("Status", "Invalid status") }));

        // Act
        var result = await _handler.HandleAsync(student.Id, request, CancellationToken.None);

        // Assert
        result.IsSuccess.Should().BeFalse();
        result.Error.Should().NotBeNull();
    }

    #endregion

    #region Helper Methods

    private async Task<Student> CreateStudentAsync()
    {
        var invitation = Invitation.Create("test@example.com", Guid.NewGuid().ToString("N"));
        _dbContext.Invitations.Add(invitation);
        await _dbContext.SaveChangesAsync();

        var student = Student.CreateFromInvitation("test@example.com", "John", "Doe", invitation.Id);
        _dbContext.Students.Add(student);
        await _dbContext.SaveChangesAsync();

        return student;
    }

    #endregion
}
