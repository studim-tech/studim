namespace Studim.Api.Features.DocumentType;

#region Models

public record DocumentTypeCreateRequest(
    string Name,
    string Code,
    string Stage,
    string? Description,
    DateOnly? DeadlineAt);

public record DocumentTypeUpdateRequest(
    string? Name,
    string? Code,
    string? Stage,
    string? Description,
    DateOnly? DeadlineAt);

public record DocumentTypeResponse(
    long Id,
    string Name,
    string Code,
    string Stage,
    string? Description,
    DateOnly? DeadlineAt,
    DateTime CreatedAt,
    DateTime? UpdatedAt);

public record DocumentTypeListItem(
    long Id,
    string Name,
    string Code,
    string Stage,
    string? Description,
    DateOnly? DeadlineAt,
    DateTime CreatedAt,
    DateTime? UpdatedAt);

#endregion
