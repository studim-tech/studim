using Microsoft.EntityFrameworkCore;
using Studim.Api.Common;
using Studim.Api.Domain;
using Studim.Api.Features.Student.Delete;
using Studim.Api.Infrastructure;

namespace Studim.Api.Tests.Unit.Handlers;

public class DeleteStudentHandlerTests : IDisposable
{
    private readonly AppDbContext _dbContext;
    private readonly DeleteStudentHandler _handler;

    public DeleteStudentHandlerTests()
    {
        var options = new DbContextOptionsBuilder<AppDbContext>()
            .UseInMemoryDatabase(databaseName: Guid.NewGuid().ToString())
            .Options;

        _dbContext = new AppDbContext(options);
        _handler = new DeleteStudentHandler(_dbContext);
    }

    public void Dispose()
    {
        _dbContext.Database.EnsureDeleted();
        _dbContext.Dispose();
    }

    #region Success Scenarios

    [Fact]
    public async Task Handle_WithExistingStudent_ShouldReturnSuccess()
    {
        // Arrange
        var student = Student.CreateFromInvitation("test@example.com", "John", "Doe", 1);
        _dbContext.Students.Add(student);
        await _dbContext.SaveChangesAsync();

        // Act
        var result = await _handler.Handle(student.Id, CancellationToken.None);

        // Assert
        result.IsSuccess.Should().BeTrue();
    }

    [Fact]
    public async Task Handle_WithExistingStudent_ShouldSoftDeleteStudent()
    {
        // Arrange
        var student = Student.CreateFromInvitation("test@example.com", "John", "Doe", 1);
        _dbContext.Students.Add(student);
        await _dbContext.SaveChangesAsync();

        // Act
        await _handler.Handle(student.Id, CancellationToken.None);

        // Assert - Reload from database
        _dbContext.ChangeTracker.Clear();
        var deletedStudent = await _dbContext.Students
            .IgnoreQueryFilters()
            .FirstOrDefaultAsync(s => s.Id == student.Id);
        
        deletedStudent.Should().NotBeNull();
        deletedStudent!.DeletedAt.Should().NotBeNull();
        deletedStudent.DeletedAt.Should().BeCloseTo(DateTime.UtcNow, TimeSpan.FromSeconds(1));
    }

    [Fact]
    public async Task Handle_ShouldNotHardDeleteStudent()
    {
        // Arrange
        var student = Student.CreateFromInvitation("test@example.com", "John", "Doe", 1);
        _dbContext.Students.Add(student);
        await _dbContext.SaveChangesAsync();
        var studentId = student.Id;

        // Act
        await _handler.Handle(studentId, CancellationToken.None);

        // Assert - Student should still exist in database (soft delete)
        _dbContext.ChangeTracker.Clear();
        var studentExists = await _dbContext.Students
            .IgnoreQueryFilters()
            .AnyAsync(s => s.Id == studentId);
        
        studentExists.Should().BeTrue();
    }

    #endregion

    #region Not Found Scenarios

    [Fact]
    public async Task Handle_WithNonExistentStudent_ShouldReturnNotFoundError()
    {
        // Arrange
        var nonExistentId = 999L;

        // Act
        var result = await _handler.Handle(nonExistentId, CancellationToken.None);

        // Assert
        result.IsFailure.Should().BeTrue();
        result.Error.Code.Should().Be("NotFound");
        result.Error.Description.Should().Contain("999");
    }

    [Fact]
    public async Task Handle_WithAlreadyDeletedStudent_ShouldReturnNotFoundError()
    {
        // Arrange
        var student = Student.CreateFromInvitation("test@example.com", "John", "Doe", 1);
        student.Delete(); // Already soft deleted
        _dbContext.Students.Add(student);
        await _dbContext.SaveChangesAsync();

        // Act - With query filter, this student should not be found
        var result = await _handler.Handle(student.Id, CancellationToken.None);

        // Assert - EF Core InMemory provider applies query filters
        result.IsFailure.Should().BeTrue();
        result.Error.Code.Should().Be("NotFound");
    }

    #endregion
}
