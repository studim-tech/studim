using Studim.Api.Domain;
using Studim.Api.Features.Curator;
using Studim.Api.Features.Student;

namespace Studim.Api.Features.User;

public record UserDetailResponse(
    long Id,
    string Email,
    UserRole Role,
    StudentDetailResponse? Student,
    CuratorDetailResponse? Curator,
    DateTime? LastLoginAt,
    DateTime CreatedAt);

public record UserResponse(
    long Id,
    string Email,
    UserRole Role);