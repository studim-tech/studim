using Studim.Api.Domain;
using Studim.Api.Features.Address;
using Studim.Api.Features.Contact;
using Studim.Api.Features.Curator;
using Studim.Api.Features.User;

namespace Studim.Api.Features.Student;

#region Student Requests

/// <summary>
/// Request for creating a new student profile.
/// </summary>
public record StudentCreateRequest(
    string FirstName,
    string LastName,
    DateOnly DateOfBirth);

/// <summary>
/// Request for updating an existing student.
/// All fields are optional for partial updates.
/// </summary>
public record StudentUpdateRequest(
    string? FirstName,
    string? LastName,
    DateOnly? DateOfBirth,
    long? CuratorId);

#endregion

#region Student Responses

/// <summary>
/// Standard response DTO for Student entity.
/// Used by Create, Update operations.
/// </summary>
public record StudentResponse(
    long Id,
    DateOnly DateOfBirth,
    long? CuratorId,
    string FirstName,
    string LastName);

/// <summary>
/// Detailed response DTO for Student with status info.
/// Used by GetMe operation.
/// </summary>
public record StudentDetailResponse(
    long Id,
    string FirstName,
    string LastName,
    DateOnly DateOfBirth,
    UserResponse User,
    CuratorResponse? Curator,
    StudentStatus Status,
    DateTime? StatusChangedAt,
    DateTime CreatedAt,
    DateTime? UpdatedAt);

/// <summary>
/// List item DTO for Student in GetAll operations.
/// </summary>
public record StudentListItem(
    long Id,
    DateOnly DateOfBirth,
    UserResponse User,
    CuratorResponse? Curator,
    IReadOnlyList<ContactListItem> Contacts,
    IReadOnlyList<AddressListItem> Addresses,
    StudentStatus Status,
    string FirstName,
    string LastName);

#endregion

#region Student Status Requests

/// <summary>
/// Request for updating student status.
/// </summary>
public record StudentStatusUpdateRequest(
    StudentStatus Status,
    string? Comment = null);

#endregion

#region Student Status Responses

/// <summary>
/// Response DTO for student status update.
/// </summary>
public record StudentStatusUpdateResponse(
    long StudentId,
    StudentStatus PreviousStatus,
    StudentStatus CurrentStatus,
    IReadOnlyList<StudentStatus> AllowedNextStatuses);

/// <summary>
/// Response DTO for getting next available statuses.
/// </summary>
public record StudentStatusNextResponse(
    IReadOnlyList<StudentStatus> Statuses);

/// <summary>
/// Single status history item DTO.
/// </summary>
public record StudentStatusHistoryItem(
    long Id,
    StudentStatus FromStatus,
    StudentStatus ToStatus,
    DateTime CreatedAt);

/// <summary>
/// Response DTO for student status history.
/// </summary>
public record StudentStatusHistoryResponse(
    IReadOnlyList<StudentStatusHistoryItem> History);

#endregion
