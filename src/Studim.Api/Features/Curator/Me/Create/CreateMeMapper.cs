namespace Studim.Api.Features.Curator.Me.Create;

public static class CreateMeMapper
{
    public static Domain.Curator ToDomain(this CreateMeRequest meRequest, long userId) 
        => Domain.Curator.Create(
            firstName: meRequest.FirstName,
            lastName: meRequest.LastName,
            userId: userId);

    public static CreateMeResponse ToResponse(this Domain.Curator curator) 
        => new(
            curator.Id,
            curator.FirstName,
            curator.LastName);
}
