namespace Studim.Api.Features.Curator.GetAll;

public static class GetAllMapper
{
    public static GetAllResponse ToResponse(this Domain.Curator curator)
        => new(
            curator.Id,
            curator.FirstName,
            curator.LastName,
            curator.CreatedAt,
            curator.UpdatedAt);
}
