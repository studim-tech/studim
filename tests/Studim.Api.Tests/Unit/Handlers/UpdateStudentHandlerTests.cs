using Microsoft.EntityFrameworkCore;
using Studim.Api.Common;
using Studim.Api.Domain;
using Studim.Api.Infrastructure;
using FluentValidation;
using FluentValidation.Results;
using Studim.Api.Features.Student.UpdateStudent;

namespace Studim.Api.Tests.Unit.Handlers;

public class UpdateStudentHandlerTests : IDisposable
{
    private readonly AppDbContext _dbContext;
    private readonly Mock<IValidator<UpdateStudentRequest>> _validatorMock;
    private readonly UpdateStudentHandler _handler;

    public UpdateStudentHandlerTests()
    {
        var options = new DbContextOptionsBuilder<AppDbContext>()
            .UseInMemoryDatabase(databaseName: Guid.NewGuid().ToString())
            .Options;

        _dbContext = new AppDbContext(options);
        _validatorMock = new Mock<IValidator<UpdateStudentRequest>>();
        _handler = new UpdateStudentHandler(_validatorMock.Object, _dbContext);

        // Default: validation passes
        _validatorMock
            .Setup(v => v.ValidateAsync(It.IsAny<UpdateStudentRequest>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(new ValidationResult());
    }

    public void Dispose()
    {
        _dbContext.Database.EnsureDeleted();
        _dbContext.Dispose();
    }

    #region Success Scenarios

    [Fact]
    public async Task HandleAsync_WithExistingStudent_ShouldUpdateAndReturnStudent()
    {
        // Arrange
        var student = Student.CreateFromInvitation("test@example.com", "John", "Doe", 1);
        _dbContext.Students.Add(student);
        await _dbContext.SaveChangesAsync();

        var request = new UpdateStudentRequest("Jane", "Smith");

        // Act
        var result = await _handler.HandleAsync(student.Id, request);

        // Assert
        result.IsSuccess.Should().BeTrue();
        result.Value.FirstName.Should().Be("Jane");
        result.Value.LastName.Should().Be("Smith");
        result.Value.Email.Should().Be("test@example.com"); // Email should not change
    }

    [Fact]
    public async Task HandleAsync_ShouldPersistChangesToDatabase()
    {
        // Arrange
        var student = Student.CreateFromInvitation("test@example.com", "John", "Doe", 1);
        _dbContext.Students.Add(student);
        await _dbContext.SaveChangesAsync();

        var request = new UpdateStudentRequest("Jane", "Smith");

        // Act
        await _handler.HandleAsync(student.Id, request);

        // Assert - Reload from database
        _dbContext.ChangeTracker.Clear();
        var updatedStudent = await _dbContext.Students.FindAsync(student.Id);
        updatedStudent!.FirstName.Should().Be("Jane");
        updatedStudent.LastName.Should().Be("Smith");
        updatedStudent.UpdatedAt.Should().NotBeNull();
    }

    [Fact]
    public async Task HandleAsync_ShouldNotChangeEmail()
    {
        // Arrange
        var student = Student.CreateFromInvitation("test@example.com", "John", "Doe", 1);
        _dbContext.Students.Add(student);
        await _dbContext.SaveChangesAsync();

        var request = new UpdateStudentRequest("Jane", "Smith");

        // Act
        await _handler.HandleAsync(student.Id, request);

        // Assert
        _dbContext.ChangeTracker.Clear();
        var updatedStudent = await _dbContext.Students.FindAsync(student.Id);
        updatedStudent!.Email.Should().Be("test@example.com");
    }

    #endregion

    #region Validation Failure Scenarios

    [Fact]
    public async Task HandleAsync_WithInvalidRequest_ShouldReturnValidationError()
    {
        // Arrange
        var validationFailure = new ValidationFailure("FirstName", "FirstName is required.");
        _validatorMock
            .Setup(v => v.ValidateAsync(It.IsAny<UpdateStudentRequest>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(new ValidationResult(new[] { validationFailure }));

        var student = Student.CreateFromInvitation("test@example.com", "John", "Doe", 1);
        _dbContext.Students.Add(student);
        await _dbContext.SaveChangesAsync();

        var request = new UpdateStudentRequest("", "Smith");

        // Act
        var result = await _handler.HandleAsync(student.Id, request);

        // Assert
        result.IsFailure.Should().BeTrue();
        result.Error.Code.Should().Be("Validation");
    }

    [Fact]
    public async Task HandleAsync_WithInvalidRequest_ShouldNotModifyStudent()
    {
        // Arrange
        var validationFailure = new ValidationFailure("FirstName", "FirstName is required.");
        _validatorMock
            .Setup(v => v.ValidateAsync(It.IsAny<UpdateStudentRequest>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(new ValidationResult(new[] { validationFailure }));

        var student = Student.CreateFromInvitation("test@example.com", "John", "Doe", 1);
        _dbContext.Students.Add(student);
        await _dbContext.SaveChangesAsync();

        var request = new UpdateStudentRequest("", "Smith");

        // Act
        await _handler.HandleAsync(student.Id, request);

        // Assert
        _dbContext.ChangeTracker.Clear();
        var unchangedStudent = await _dbContext.Students.FindAsync(student.Id);
        unchangedStudent!.FirstName.Should().Be("John");
        unchangedStudent.LastName.Should().Be("Doe");
    }

    #endregion

    #region Not Found Scenarios

    [Fact]
    public async Task HandleAsync_WithNonExistentStudent_ShouldReturnNotFoundError()
    {
        // Arrange
        var nonExistentId = 999L;
        var request = new UpdateStudentRequest("Jane", "Smith");

        // Act
        var result = await _handler.HandleAsync(nonExistentId, request);

        // Assert
        result.IsFailure.Should().BeTrue();
        result.Error.Code.Should().Be("NotFound");
        result.Error.Description.Should().Contain("999");
    }

    #endregion
}
