using Studim.Api.Features.User;

namespace Studim.Api.Features.Curator;

public record CuratorCreateRequest(
    string FirstName,
    string LastName);

public record CuratorUpdateRequest(
    string? FirstName,
    string? LastName);

public record CuratorResponse(
    long Id,
    string FirstName,
    string LastName);

public record CuratorDetailResponse(
    long Id,
    string FirstName,
    string LastName,
    UserResponse User,
    DateTime CreatedAt,
    DateTime? UpdatedAt);

public record CuratorListItem(
    long Id,
    string FirstName,
    string LastName,
    UserResponse User,
    DateTime CreatedAt,
    DateTime? UpdatedAt);
