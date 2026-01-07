namespace Studim.Api.Features.University;

#region Requests

/// <summary>
/// Request for creating a new university.
/// </summary>
public record UniversityCreateRequest(
    string Name);

/// <summary>
/// Request for updating an existing university.
/// All fields are optional for partial updates.
/// </summary>
public record UniversityUpdateRequest(
    string? Name);

#endregion

#region Responses

/// <summary>
/// Standard response DTO for University entity.
/// Used by Create, Update, GetById operations.
/// </summary>
public record UniversityResponse(
    long Id,
    string Name,
    DateTime CreatedAt,
    DateTime? UpdatedAt);

/// <summary>
/// List item DTO for University in GetAll operations.
/// </summary>
public record UniversityListItem(
    long Id,
    string Name,
    DateTime CreatedAt,
    DateTime? UpdatedAt);

#endregion
