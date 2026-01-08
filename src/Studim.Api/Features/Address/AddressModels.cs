using Studim.Api.Domain;

namespace Studim.Api.Features.Address;

#region Address Requests

/// <summary>
/// Request for creating a new address.
/// </summary>
public record AddressCreateRequest(
    AddressType Type,
    string Street,
    string City,
    string State,
    string ZipCode,
    string Country);

/// <summary>
/// Request for updating an existing address.
/// All fields are optional for partial updates.
/// </summary>
public record AddressUpdateRequest(
    AddressType? Type,
    string? Street,
    string? City,
    string? State,
    string? ZipCode,
    string? Country);

#endregion

#region Address Responses

/// <summary>
/// Standard response DTO for Address entity.
/// Used by Create, Update, GetById operations.
/// </summary>
public record AddressResponse(
    long Id,
    AddressType Type,
    string Street,
    string City,
    string State,
    string ZipCode,
    string Country);

/// <summary>
/// List item DTO for Address in GetAll operations.
/// </summary>
public record AddressListItem(
    long Id,
    AddressType Type,
    string Street,
    string City,
    string State,
    string ZipCode,
    string Country);

#endregion
