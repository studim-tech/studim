using Studim.Api.Domain;

namespace Studim.Api.Features.Invitation;

public sealed record InvitationCreateRequest(
    string Email,
    UserRole Role);

public sealed record InvitationResponse(
    long Id,
    string Email,
    InvitationState State,
    UserRole Role,
    DateTime ExpiresAt);

public record InvitationListItem(
    long Id,
    string Email,
    InvitationState State,
    UserRole Role,
    DateTime ExpiresAt,
    DateTime CreatedAt,
    DateTime? UpdatedAt);

public record InvitationStateUpdateRequest(
    InvitationState State);

public record InvitationStateUpdateResponse(
    long Id,
    InvitationState State,
    DateTime? UpdatedAt);
