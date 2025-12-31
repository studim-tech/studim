using Microsoft.EntityFrameworkCore;
using Studim.Api.Common;
using Studim.Api.Domain;
using Studim.Api.Features.Student.Get;
using Studim.Api.Infrastructure;

namespace Studim.Api.Tests.Unit.Handlers;

public class GetStudentHandlerTests : IDisposable
{
    private readonly AppDbContext _dbContext;
    private readonly GetStudentHandler _handler;

    public GetStudentHandlerTests()
    {
        var options = new DbContextOptionsBuilder<AppDbContext>()
            .UseInMemoryDatabase(databaseName: Guid.NewGuid().ToString())
            .Options;

        _dbContext = new AppDbContext(options);
        _handler = new GetStudentHandler(_dbContext);
    }

    public void Dispose()
    {
        _dbContext.Database.EnsureDeleted();
        _dbContext.Dispose();
    }

    #region GetByIdAsync Tests

    [Fact]
    public async Task GetByIdAsync_WithExistingStudent_ShouldReturnStudent()
    {
        // Arrange
        var student = Student.CreateFromInvitation("test@example.com", "John", "Doe", 1);
        _dbContext.Students.Add(student);
        await _dbContext.SaveChangesAsync();

        // Act
        var result = await _handler.GetByIdAsync(student.Id);

        // Assert
        result.IsSuccess.Should().BeTrue();
        result.Value.Email.Should().Be("test@example.com");
        result.Value.FirstName.Should().Be("John");
        result.Value.LastName.Should().Be("Doe");
    }

    [Fact]
    public async Task GetByIdAsync_WithNonExistentStudent_ShouldReturnNotFoundError()
    {
        // Arrange
        var nonExistentId = 999L;

        // Act
        var result = await _handler.GetByIdAsync(nonExistentId);

        // Assert
        result.IsFailure.Should().BeTrue();
        result.Error.Code.Should().Be("NotFound");
        result.Error.Description.Should().Contain("999");
    }

    [Fact]
    public async Task GetByIdAsync_WithDeletedStudent_ShouldReturnNotFoundError()
    {
        // Arrange
        var student = Student.CreateFromInvitation("test@example.com", "John", "Doe", 1);
        student.Delete(); // Soft delete
        _dbContext.Students.Add(student);
        await _dbContext.SaveChangesAsync();

        // Act
        var result = await _handler.GetByIdAsync(student.Id);

        // Assert - EF Core InMemory provider applies query filters
        result.IsFailure.Should().BeTrue();
        result.Error.Code.Should().Be("NotFound");
    }

    #endregion

    #region GetAllAsync Tests

    [Fact]
    public async Task GetAllAsync_WithNoStudents_ShouldReturnEmptyList()
    {
        // Act
        var result = await _handler.GetAllAsync();

        // Assert
        result.IsSuccess.Should().BeTrue();
        result.Value.Students.Should().BeEmpty();
    }

    [Fact]
    public async Task GetAllAsync_WithMultipleStudents_ShouldReturnAllStudents()
    {
        // Arrange
        var student1 = Student.CreateFromInvitation("john@example.com", "John", "Doe", 1);
        var student2 = Student.CreateFromInvitation("jane@example.com", "Jane", "Smith", 2);
        var student3 = Student.CreateFromInvitation("bob@example.com", "Bob", "Wilson", 3);
        
        _dbContext.Students.AddRange(student1, student2, student3);
        await _dbContext.SaveChangesAsync();

        // Act
        var result = await _handler.GetAllAsync();

        // Assert
        result.IsSuccess.Should().BeTrue();
        result.Value.Students.Should().HaveCount(3);
    }

    [Fact]
    public async Task GetAllAsync_ShouldReturnCorrectStudentData()
    {
        // Arrange
        var student = Student.CreateFromInvitation("test@example.com", "John", "Doe", 1);
        _dbContext.Students.Add(student);
        await _dbContext.SaveChangesAsync();

        // Act
        var result = await _handler.GetAllAsync();

        // Assert
        result.IsSuccess.Should().BeTrue();
        var returnedStudent = result.Value.Students.First();
        returnedStudent.Email.Should().Be("test@example.com");
        returnedStudent.FirstName.Should().Be("John");
        returnedStudent.LastName.Should().Be("Doe");
    }

    #endregion
}
