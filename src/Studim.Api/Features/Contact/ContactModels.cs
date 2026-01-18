namespace Studim.Api.Features.Contact;

#region Contact Requests

/// <summary>
/// Request for creating a new contact.
/// </summary>
public record ContactCreateRequest(
    string Name,
    string? PhoneNumber,
    string? Email,
    string? Description);

/// <summary>
/// Request for updating an existing contact.
/// All fields are optional for partial updates.
/// </summary>
public record ContactUpdateRequest(
    string? Name,
    string? PhoneNumber,
    string? Email,
    string? Description);

#endregion

#region Contact Responses

/// <summary>
/// Standard response DTO for Contact entity.
/// Used by Create, Update, GetById operations.
/// </summary>
public record ContactResponse(
    long Id,
    string Name,
    string? PhoneNumber,
    string? Email,
    string? Description);

/// <summary>
/// Detailed response DTO for Contact entity.
/// </summary>
public record ContactDetailResponse(
    long Id,
    string Name,
    long StudentId,
    string? PhoneNumber,
    string? Email,
    string? Description,
    DateTime CreatedAt,
    DateTime? UpdatedAt);

/// <summary>
/// List item DTO for Contact in GetAll operations.
/// </summary>
public record ContactListItem(
    long Id,
    string Name,
    string? PhoneNumber,
    string? Email);

#endregion
