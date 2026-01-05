namespace Studim.Api.Features.Curator.Me.Get;

public static class GetMeMapper
{
    public static GetMeCuratorResponse ToResponse(
        this Domain.Curator curator) => new(
            curator.Id,
            curator.FirstName,
            curator.LastName,
            curator.CreatedAt,
            curator.UpdatedAt);
}