namespace Studim.Api.Features.Curator.Me.Update;

public static class UpdateMeMapper
{
    public static UpdateMeResponse ToResponse(
        this Domain.Curator curator) => new(
            CuratorId: curator.Id,
            FirstName: curator.FirstName,
            LastName: curator.LastName
        );
}