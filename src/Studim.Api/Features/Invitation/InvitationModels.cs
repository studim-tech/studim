using Studim.Api.Domain;

namespace Studim.Api.Features.Invitation;

public sealed record InvitationCreateRequest(
    string Email,
    UserRole Role);

public sealed record InvitationResponse(
    Guid Id,
    string Email,
    InvitationState State,
    UserRole Role,
    DateTime ExpiresAt);

public record InvitationListItem(
    Guid Id,
    string Email,
    InvitationState State,
    UserRole Role,
    DateTime ExpiresAt,
    DateTime CreatedAt,
    DateTime? UpdatedAt);

public record InvitationStateUpdateRequest(
    InvitationState State);

public record InvitationStateUpdateResponse(
    Guid Id,
    InvitationState State,
    DateTime? UpdatedAt);
