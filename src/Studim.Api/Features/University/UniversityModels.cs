namespace Studim.Api.Features.University;

#region University Requests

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

#region University Responses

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

#region Specialization Requests

/// <summary>
/// Request for creating a new specialization.
/// </summary>
public record SpecializationCreateRequest(
    string Name);

/// <summary>
/// Request for updating an existing specialization.
/// All fields are optional for partial updates.
/// </summary>
public record SpecializationUpdateRequest(
    string? Name);

#endregion

#region Specialization Responses

/// <summary>
/// Standard response DTO for Specialization entity.
/// Used by Create, Update, GetById operations.
/// </summary>
public record SpecializationResponse(
    long Id,
    long UniversityId,
    string Name,
    DateTime CreatedAt,
    DateTime? UpdatedAt);

/// <summary>
/// Detailed response DTO for Specialization with University info.
/// Used by GetById operation.
/// </summary>
public record SpecializationDetailResponse(
    long Id,
    long UniversityId,
    string? UniversityName,
    string Name,
    DateTime CreatedAt,
    DateTime? UpdatedAt);

/// <summary>
/// List item DTO for Specialization in GetAll operations.
/// </summary>
public record SpecializationListItem(
    long Id,
    long UniversityId,
    string Name,
    DateTime CreatedAt,
    DateTime? UpdatedAt);

#endregion
