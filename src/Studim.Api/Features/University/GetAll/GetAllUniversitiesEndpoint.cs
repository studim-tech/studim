using Microsoft.AspNetCore.Mvc;
using Studim.Api.Common.Pagination;
using Studim.Api.Common.Result;
using Studim.Api.Features.Auth;

namespace Studim.Api.Features.University.GetAll;

public static class GetAllUniversitiesEndpoint
{
    public static void MapGetAllUniversitiesEndpoint(this IEndpointRouteBuilder app)
    {
        app.MapGet("/", async (
            [AsParameters] PaginationRequest pagination,
            [FromQuery] string? filter,
            [FromServices] IGetAllUniversitiesHandler handler,
            CancellationToken cancellationToken) =>
        {
            var response = await handler.HandleAsync(pagination, filter, cancellationToken);
            return response.ToApiResult();
        })
        .WithTags("Universities")
        .Produces<PaginatedResponse<UniversityDto>>()
        .RequireAuthorization(AuthExtensions.Policies.CuratorOnly);
    }
}
