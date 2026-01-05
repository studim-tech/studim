namespace Studim.Api.Features.Curator.CreateCurator;

public static class CreateCuratorMapper
{
    public static Domain.Curator ToDomain(this CreateCuratorRequest request, long userId) 
        => Domain.Curator.Create(
            firstName: request.FirstName,
            lastName: request.LastName,
            userId: userId);

    public static CreateCuratorResponse ToCreateCuratorResponse(this Domain.Curator curator) 
        => new(
            curator.Id,
            curator.FirstName,
            curator.LastName);
}
