using System.Security.Claims;
using Microsoft.EntityFrameworkCore;
using Studim.Api.Domain;
using Studim.Api.Features.User.Me.Get;
using Studim.Api.Infrastructure;

namespace Studim.Api.Tests.Unit.User.GetMe;

public class GetMeHandlerTests : IDisposable
{
    private readonly AppDbContext _dbContext;
    private readonly GetMeHandler _meHandler;

    public GetMeHandlerTests()
    {
        var options = new DbContextOptionsBuilder<AppDbContext>()
            .UseInMemoryDatabase(databaseName: Guid.NewGuid().ToString())
            .Options;
        
        _dbContext = new AppDbContext(options);
        _meHandler = new GetMeHandler(_dbContext);
    }

    [Fact]
    public async Task HandleAsync_WithValidUser_ShouldReturnUserInfo()
    {
        // Arrange
        var user = Studim.Api.Domain.User.Create(
            email: "test@example.com",
            externalProviderId: "google-123",
            provider: ExternalProvider.Google,
            role: UserRole.Student,
            invitationId: Guid.NewGuid());
        
        _dbContext.Users.Add(user);
        await _dbContext.SaveChangesAsync();

        var claims = new List<Claim>
        {
            new("user_id", user.Id.ToString())
        };
        var identity = new ClaimsIdentity(claims, "Test");
        var principal = new ClaimsPrincipal(identity);

        // Act
        var result = await _meHandler.HandleAsync(principal, CancellationToken.None);

        // Assert
        result.IsSuccess.Should().BeTrue();
        result.Value.Email.Should().Be("test@example.com");
        result.Value.Role.Should().Be(UserRole.Student);
    }

    [Fact]
    public async Task HandleAsync_WithoutUserIdClaim_ShouldReturnError()
    {
        // Arrange
        var claims = new List<Claim>();
        var identity = new ClaimsIdentity(claims, "Test");
        var principal = new ClaimsPrincipal(identity);

        // Act
        var result = await _meHandler.HandleAsync(principal, CancellationToken.None);

        // Assert
        result.IsFailure.Should().BeTrue();
    }

    [Fact]
    public async Task HandleAsync_WithNonExistentUser_ShouldReturnError()
    {
        // Arrange
        var claims = new List<Claim>
        {
            new("user_id", "999")
        };
        var identity = new ClaimsIdentity(claims, "Test");
        var principal = new ClaimsPrincipal(identity);

        // Act
        var result = await _meHandler.HandleAsync(principal, CancellationToken.None);

        // Assert
        result.IsFailure.Should().BeTrue();
    }

    [Fact]
    public async Task HandleAsync_WithStudentUser_ShouldIncludeStudentInfo()
    {
        // Arrange
        var user = Studim.Api.Domain.User.Create(
            email: "student@example.com",
            externalProviderId: "google-456",
            provider: ExternalProvider.Google,
            role: UserRole.Student,
            invitationId: Guid.NewGuid());
        
        _dbContext.Users.Add(user);
        await _dbContext.SaveChangesAsync();

        var student = Studim.Api.Domain.Student.CreateFromInvitation(
            firstName: "John",
            lastName: "Doe",
            phoneNumber: "1234567890",
            dateOfBirth: new DateOnly(2000, 1, 1),
            userId: user.Id);
        
        _dbContext.Students.Add(student);
        await _dbContext.SaveChangesAsync();

        var claims = new List<Claim>
        {
            new("user_id", user.Id.ToString())
        };
        var identity = new ClaimsIdentity(claims, "Test");
        var principal = new ClaimsPrincipal(identity);

        // Act
        var result = await _meHandler.HandleAsync(principal, CancellationToken.None);

        // Assert
        result.IsSuccess.Should().BeTrue();
        result.Value.Student.Should().NotBeNull();
        result.Value.Student!.FirstName.Should().Be("John");
        result.Value.Student!.LastName.Should().Be("Doe");
    }

    public void Dispose()
    {
        _dbContext.Dispose();
    }
}
