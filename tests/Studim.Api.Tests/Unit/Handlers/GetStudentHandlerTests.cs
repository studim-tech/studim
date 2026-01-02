using Microsoft.EntityFrameworkCore;
using Studim.Api.Common.Pagination;
using Studim.Api.Domain;
using Studim.Api.Features.Student.GetAllStudents;
using Studim.Api.Features.Student.GetStudent;
using Studim.Api.Infrastructure;

namespace Studim.Api.Tests.Unit.Handlers;

public class GetStudentHandlerTests : IDisposable
{
    private readonly AppDbContext _dbContext;
    private readonly GetStudentHandler _getStudentHandler;
    private readonly GetAllStudentsHandler _getAllStudentsHandler;
    private readonly PaginationRequest _defaultPagination = new();

    public GetStudentHandlerTests()
    {
        var options = new DbContextOptionsBuilder<AppDbContext>()
            .UseInMemoryDatabase(databaseName: Guid.NewGuid().ToString())
            .Options;

        _dbContext = new AppDbContext(options);
        _getStudentHandler = new GetStudentHandler(_dbContext);
        _getAllStudentsHandler = new GetAllStudentsHandler(_dbContext);
    }

    public void Dispose()
    {
        _dbContext.Database.EnsureDeleted();
        _dbContext.Dispose();
    }

    #region GetStudentHandler Tests

    [Fact]
    public async Task HandleAsync_WithExistingStudent_ShouldReturnStudent()
    {
        // Arrange
        var student = Student.CreateFromInvitation("test@example.com", "John", "Doe", 1);
        _dbContext.Students.Add(student);
        await _dbContext.SaveChangesAsync();

        // Act
        var result = await _getStudentHandler.HandleAsync(student.Id, CancellationToken.None);

        // Assert
        result.IsSuccess.Should().BeTrue();
        result.Value.Email.Should().Be("test@example.com");
        result.Value.FirstName.Should().Be("John");
        result.Value.LastName.Should().Be("Doe");
    }

    [Fact]
    public async Task HandleAsync_WithNonExistentStudent_ShouldReturnNotFoundError()
    {
        // Arrange
        var nonExistentId = 999L;

        // Act
        var result = await _getStudentHandler.HandleAsync(nonExistentId, CancellationToken.None);

        // Assert
        result.IsFailure.Should().BeTrue();
        result.Error.Code.Should().Be("NotFound");
        result.Error.Description.Should().Contain("999");
    }
    
    #endregion

    #region GetAllStudentsHandler Tests

    [Fact]
    public async Task GetAllAsync_WithNoStudents_ShouldReturnEmptyList()
    {
        // Act
        var result = await _getAllStudentsHandler.HandleAsync(_defaultPagination, null, CancellationToken.None);

        // Assert
        result.IsSuccess.Should().BeTrue();
        result.Value.Items.Should().BeEmpty();
        result.Value.Pagination.Total.Should().Be(0);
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
        var result = await _getAllStudentsHandler.HandleAsync(_defaultPagination, null, CancellationToken.None);

        // Assert
        result.IsSuccess.Should().BeTrue();
        result.Value.Items.Should().HaveCount(3);
        result.Value.Pagination.Total.Should().Be(3);
    }

    [Fact]
    public async Task GetAllAsync_ShouldReturnCorrectStudentData()
    {
        // Arrange
        var student = Student.CreateFromInvitation("test@example.com", "John", "Doe", 1);
        _dbContext.Students.Add(student);
        await _dbContext.SaveChangesAsync();

        // Act
        var result = await _getAllStudentsHandler.HandleAsync(_defaultPagination, null, CancellationToken.None);

        // Assert
        result.IsSuccess.Should().BeTrue();
        var returnedStudent = result.Value.Items.First();
        returnedStudent.Email.Should().Be("test@example.com");
        returnedStudent.FirstName.Should().Be("John");
        returnedStudent.LastName.Should().Be("Doe");
    }

    [Fact]
    public async Task GetAllAsync_WithPagination_ShouldReturnCorrectPage()
    {
        // Arrange
        for (int i = 1; i <= 25; i++)
        {
            var student = Student.CreateFromInvitation($"student{i}@example.com", $"First{i}", $"Last{i}", i);
            _dbContext.Students.Add(student);
        }
        await _dbContext.SaveChangesAsync();

        var pagination = new PaginationRequest(Page: 2, Limit: 10);

        // Act
        var result = await _getAllStudentsHandler.HandleAsync(pagination, null, CancellationToken.None);

        // Assert
        result.IsSuccess.Should().BeTrue();
        result.Value.Items.Should().HaveCount(10);
        result.Value.Pagination.Total.Should().Be(25);
        result.Value.Pagination.Page.Should().Be(2);
        result.Value.Pagination.Limit.Should().Be(10);
        result.Value.Pagination.TotalPages.Should().Be(3);
    }

    [Fact]
    public async Task GetAllAsync_WithSorting_ShouldReturnSortedResults()
    {
        // Arrange
        var studentA = Student.CreateFromInvitation("a@example.com", "Alice", "Zeta", 1);
        var studentB = Student.CreateFromInvitation("b@example.com", "Bob", "Alpha", 2);
        var studentC = Student.CreateFromInvitation("c@example.com", "Charlie", "Beta", 3);
        
        _dbContext.Students.AddRange(studentA, studentB, studentC);
        await _dbContext.SaveChangesAsync();

        var pagination = new PaginationRequest(OrderBy: "lastName:asc");

        // Act
        var result = await _getAllStudentsHandler.HandleAsync(pagination, null, CancellationToken.None);

        // Assert
        result.IsSuccess.Should().BeTrue();
        var students = result.Value.Items.ToList();
        students[0].LastName.Should().Be("Alpha");
        students[1].LastName.Should().Be("Beta");
        students[2].LastName.Should().Be("Zeta");
    }

    [Fact]
    public async Task GetAllAsync_WithDescendingSorting_ShouldReturnDescendingResults()
    {
        // Arrange
        var studentA = Student.CreateFromInvitation("a@example.com", "Alice", "Zeta", 1);
        var studentB = Student.CreateFromInvitation("b@example.com", "Bob", "Alpha", 2);
        
        _dbContext.Students.AddRange(studentA, studentB);
        await _dbContext.SaveChangesAsync();

        var pagination = new PaginationRequest(OrderBy: "lastName:desc");

        // Act
        var result = await _getAllStudentsHandler.HandleAsync(pagination, null, CancellationToken.None);

        // Assert
        result.IsSuccess.Should().BeTrue();
        var students = result.Value.Items.ToList();
        students[0].LastName.Should().Be("Zeta");
        students[1].LastName.Should().Be("Alpha");
    }

    [Fact]
    public async Task GetAllAsync_WithMultipleSorting_ShouldApplyAllSorts()
    {
        // Arrange
        var student1 = Student.CreateFromInvitation("a@example.com", "Alice", "Smith", 1);
        var student2 = Student.CreateFromInvitation("b@example.com", "Bob", "Smith", 2);
        var student3 = Student.CreateFromInvitation("c@example.com", "Charlie", "Doe", 3);
        
        _dbContext.Students.AddRange(student1, student2, student3);
        await _dbContext.SaveChangesAsync();

        var pagination = new PaginationRequest(OrderBy: "lastName:asc,firstName:desc");

        // Act
        var result = await _getAllStudentsHandler.HandleAsync(pagination, null, CancellationToken.None);

        // Assert
        result.IsSuccess.Should().BeTrue();
        var students = result.Value.Items.ToList();
        students[0].LastName.Should().Be("Doe");
        students[1].FirstName.Should().Be("Bob"); // Smith, Bob before Alice (desc)
        students[2].FirstName.Should().Be("Alice");
    }

    [Fact]
    public async Task GetAllAsync_WithInvalidSortField_ShouldUseDefaultSort()
    {
        // Arrange
        var student = Student.CreateFromInvitation("test@example.com", "John", "Doe", 1);
        _dbContext.Students.Add(student);
        await _dbContext.SaveChangesAsync();

        var pagination = new PaginationRequest(OrderBy: "invalidField:asc");

        // Act
        var result = await _getAllStudentsHandler.HandleAsync(pagination, null, CancellationToken.None);

        // Assert
        result.IsSuccess.Should().BeTrue();
        result.Value.Items.Should().HaveCount(1);
        result.Value.Pagination.OrderBy.Should().ContainKey("id"); // Default sort
    }

    #endregion
}
