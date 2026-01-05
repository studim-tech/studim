using Microsoft.AspNetCore.Mvc;
using Studim.Api.Common.Pagination;
using Studim.Api.Common.Result;

namespace Studim.Api.Features.Curator.GetAllCurators;

public static class GetAllCuratorsEndpoint
{
    public static void MapGetAllCuratorsEndpoints(this IEndpointRouteBuilder app)
    {
        app.MapGet("/", async (
            [AsParameters] PaginationRequest pagination,
            [FromQuery] string? filter,
            [FromServices] IGetAllCuratorsHandler handler,
            CancellationToken ct) =>
        {
            var response = await handler.HandleAsync(pagination, filter, ct);
            return response.ToApiResult();
        })
        .Produces<PaginatedResponse<GetAllCuratorsResponse>>();
    }
}
