using Studim.Api.Common.Pagination;

namespace Studim.Api.Features.Curator.GetAllCurators;

public static class GetAllCuratorsMapper
{
    public static GetAllCuratorsResponse ToGetAllCuratorsResponse(this Domain.Curator curator)
        => new(
            curator.Id,
            curator.FirstName,
            curator.LastName,
            curator.CreatedAt,
            curator.UpdatedAt);
}
