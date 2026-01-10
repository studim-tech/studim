using Studim.Api.Domain;

namespace Studim.Api.Features.Enrollment;

#region Enrollment Requests

/// <summary>
/// Request for creating a new enrollment.
/// </summary>
public record EnrollmentCreateRequest(
    long SpecializationId);

/// <summary>
/// Request for updating an existing enrollment.
/// All fields are optional for partial updates.
/// </summary>
public record EnrollmentUpdateRequest(
    long? SpecializationId);

#endregion

#region Enrollment Responses

/// <summary>
/// Standard response DTO for Enrollment entity.
/// Used by GetById, Update operations.
/// </summary>
public record EnrollmentResponse(
    long Id,
    long StudentId,
    long SpecializationId,
    EnrollmentStatus Status,
    DateTime CreatedAt,
    DateTime? UpdatedAt,
    DateTime? StatusChangedAt);

/// <summary>
/// Detailed response DTO for Enrollment with University name.
/// Used by GetMe operation.
/// </summary>
public record EnrollmentDetailResponse(
    long Id,
    long StudentId,
    long SpecializationId,
    string? SpecializationName,
    long UniversityId,
    string? UniversityName,
    EnrollmentStatus Status,
    DateTime CreatedAt,
    DateTime? UpdatedAt,
    DateTime? StatusChangedAt);

/// <summary>
/// List item DTO for Enrollment in GetAll operations.
/// </summary>
public record EnrollmentListItem(
    long Id,
    long StudentId,
    string StudentName,
    long SpecializationId,
    string SpecializationName,
    EnrollmentStatus Status,
    DateTime CreatedAt,
    DateTime? UpdatedAt,
    DateTime? StatusChangedAt);

#endregion

#region Enrollment Status Requests

/// <summary>
/// Request for updating enrollment status.
/// </summary>
public record EnrollmentStatusUpdateRequest(
    EnrollmentStatus Status);

#endregion

#region Enrollment Status Responses

/// <summary>
/// Response DTO for getting next available statuses.
/// </summary>
public record EnrollmentStatusNextResponse(
    IReadOnlyList<EnrollmentStatus> Statuses);

/// <summary>
/// Single status history item DTO.
/// </summary>
public record EnrollmentStatusHistoryItem(
    long Id,
    EnrollmentStatus FromStatus,
    EnrollmentStatus ToStatus,
    DateTime CreatedAt);

/// <summary>
/// Response DTO for enrollment status history.
/// </summary>
public record EnrollmentStatusHistoryResponse(
    IReadOnlyList<EnrollmentStatusHistoryItem> History);

#endregion
