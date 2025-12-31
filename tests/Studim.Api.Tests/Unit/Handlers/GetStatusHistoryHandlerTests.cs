using Microsoft.EntityFrameworkCore;
using Studim.Api.Domain;
using Studim.Api.Features.Student.GetStatus;
using Studim.Api.Infrastructure;

namespace Studim.Api.Tests.Unit.Handlers;

public class GetStatusHistoryHandlerTests : IAsyncLifetime
{
    private readonly AppDbContext _dbContext;
    private readonly GetStudentStatusHandler _handler;

    public GetStatusHistoryHandlerTests()
    {
        var options = new DbContextOptionsBuilder<AppDbContext>()
            .UseInMemoryDatabase(databaseName: Guid.NewGuid().ToString())
            .Options;

        _dbContext = new AppDbContext(options);
        _handler = new GetStudentStatusHandler(_dbContext);
    }

    public Task InitializeAsync() => Task.CompletedTask;

    public async Task DisposeAsync()
    {
        await _dbContext.DisposeAsync();
    }

    #region HandleAsync Tests

    [Fact]
    public async Task HandleAsync_WithNonExistentStudent_ShouldReturnNotFoundError()
    {
        // Act
        var result = await _handler.HandleHistoryStatusesAsync(999, CancellationToken.None);

        // Assert
        result.IsSuccess.Should().BeFalse();
        result.Error!.Code.Should().Be("NotFound");
    }

    [Fact]
    public async Task HandleAsync_WithNoHistory_ShouldReturnEmptyList()
    {
        // Arrange
        var student = await CreateStudentAsync();

        // Act
        var result = await _handler.HandleHistoryStatusesAsync(student.Id, CancellationToken.None);

        // Assert
        result.IsSuccess.Should().BeTrue();
        result.Value!.StatusHistories.Should().BeEmpty();
    }

    [Fact]
    public async Task HandleAsync_WithHistory_ShouldReturnHistoryRecords()
    {
        // Arrange
        var student = await CreateStudentAsync();
        await CreateHistoryRecordAsync(student.Id, StudentStatus.Application, StudentStatus.Relocation, "First transition");
        await CreateHistoryRecordAsync(student.Id, StudentStatus.Relocation, StudentStatus.Legalization, "Second transition");

        // Act
        var result = await _handler.HandleHistoryStatusesAsync(student.Id, CancellationToken.None);

        // Assert
        result.IsSuccess.Should().BeTrue();
        result.Value!.StatusHistories.Should().HaveCount(2);
    }

    [Fact]
    public async Task HandleAsync_ShouldReturnHistoryOrderedByCreatedAtDescending()
    {
        // Arrange
        var student = await CreateStudentAsync();
        await CreateHistoryRecordAsync(student.Id, StudentStatus.Application, StudentStatus.Relocation, "First");
        await Task.Delay(10); // Ensure different timestamps
        await CreateHistoryRecordAsync(student.Id, StudentStatus.Relocation, StudentStatus.Legalization, "Second");

        // Act
        var result = await _handler.HandleHistoryStatusesAsync(student.Id, CancellationToken.None);

        // Assert
        result.IsSuccess.Should().BeTrue();
        result.Value!.StatusHistories[0].ToStatus.Should().Be(StudentStatus.Legalization);
        result.Value.StatusHistories[1].ToStatus.Should().Be(StudentStatus.Relocation);
    }

    [Fact]
    public async Task HandleAsync_ShouldReturnCorrectHistoryFields()
    {
        // Arrange
        var student = await CreateStudentAsync();
        await CreateHistoryRecordAsync(student.Id, StudentStatus.Application, StudentStatus.Relocation, "Test comment");

        // Act
        var result = await _handler.HandleHistoryStatusesAsync(student.Id, CancellationToken.None);

        // Assert
        result.IsSuccess.Should().BeTrue();
        var history = result.Value!.StatusHistories.Single();
        history.FromStatus.Should().Be(StudentStatus.Application);
        history.ToStatus.Should().Be(StudentStatus.Relocation);
        history.Comment.Should().Be("Test comment");
        history.CreatedAt.Should().BeCloseTo(DateTime.UtcNow, TimeSpan.FromSeconds(5));
    }

    [Fact]
    public async Task HandleAsync_ShouldNotReturnOtherStudentsHistory()
    {
        // Arrange
        var student1 = await CreateStudentAsync("student1@example.com");
        var student2 = await CreateStudentAsync("student2@example.com");
        
        await CreateHistoryRecordAsync(student1.Id, StudentStatus.Application, StudentStatus.Relocation, "Student 1");
        await CreateHistoryRecordAsync(student2.Id, StudentStatus.Application, StudentStatus.Archived, "Student 2");

        // Act
        var result = await _handler.HandleHistoryStatusesAsync(student1.Id, CancellationToken.None);

        // Assert
        result.IsSuccess.Should().BeTrue();
        result.Value.StatusHistories.Should().HaveCount(1);
        result.Value!.StatusHistories.Single().Comment.Should().Be("Student 1");
    }

    #endregion

    #region Helper Methods

    private async Task<Student> CreateStudentAsync(string email = "test@example.com")
    {
        var invitation = Invitation.Create(email, Guid.NewGuid().ToString("N"));
        _dbContext.Invitations.Add(invitation);
        await _dbContext.SaveChangesAsync();

        var student = Student.CreateFromInvitation(email, "John", "Doe", invitation.Id);
        _dbContext.Students.Add(student);
        await _dbContext.SaveChangesAsync();

        return student;
    }

    private async Task CreateHistoryRecordAsync(long studentId, StudentStatus from, StudentStatus to, string? comment = null)
    {
        var history = StudentStatusHistory.Create(studentId, from, to, comment);
        _dbContext.StudentStatusHistory.Add(history);
        await _dbContext.SaveChangesAsync();
    }

    #endregion
}
