using Microsoft.AspNetCore.Mvc;
using Studim.Api.Common.Pagination;
using Studim.Api.Common.Result;
using Studim.Api.Features.Auth;

namespace Studim.Api.Features.Curator.GetAll;

public static class GetAllEndpoint
{
    public static void MapGetAllEndpoint(this IEndpointRouteBuilder app)
    {
        app.MapGet("/", async (
            [AsParameters] PaginationRequest pagination,
            [FromQuery] string? filter,
            [FromQuery] string? searchTerm,
            [FromServices] IGetAllHandler handler,
            CancellationToken ct) =>
        {
            var response = await handler.HandleAsync(pagination, filter, searchTerm, ct);
            return response.ToApiResult();
        })
        .WithTags("Curators")
        .Produces<PaginatedResponse<CuratorListItem>>()
        .RequireAuthorization(AuthExtensions.Policies.CuratorOnly);

    }
}
