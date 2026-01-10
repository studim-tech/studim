using Studim.Api.Features.User;

namespace Studim.Api.Features.Curator;

public static class CuratorMapper
{
    public static Domain.Curator ToDomain(this CuratorCreateRequest request, long userId)
        => Domain.Curator.Create(
            firstName: request.FirstName,
            lastName: request.LastName,
            userId: userId);

    public static CuratorResponse ToResponse(this Domain.Curator curator)
        => new(
            curator.Id,
            curator.FirstName,
            curator.LastName);

    public static CuratorDetailResponse ToDetailResponse(this Domain.Curator curator)
        => new(
            curator.Id,
            curator.FirstName,
            curator.LastName,
            curator.User!.ToResponse(),
            curator.CreatedAt,
            curator.UpdatedAt);

    public static CuratorListItem ToListItem(this Domain.Curator curator)
        => new(
            curator.Id,
            curator.FirstName,
            curator.LastName,
            curator.User!.ToResponse(),
            curator.CreatedAt,
            curator.UpdatedAt);
}
