using Microsoft.AspNetCore.Mvc;
using Studim.Api.Common.Pagination;
using Studim.Api.Common.Result;
using Studim.Api.Features.Auth;

namespace Studim.Api.Features.University.GetAll;

public static class GetAllEndpoint
{
    public static void MapGetAllUniversitiesEndpoint(this IEndpointRouteBuilder app)
    {
        app.MapGet("/", async (
            [AsParameters] PaginationRequest pagination,
            [FromQuery] string? filter,
            [FromQuery] string? searchTerm,
            [FromServices] IGetAllUniversitiesHandler handler,
            CancellationToken cancellationToken) =>
        {
            var response = await handler.HandleAsync(pagination, filter, searchTerm, cancellationToken);
            return response.ToApiResult();
        })
        .WithTags("Universities")
        .Produces<PaginatedResponse<UniversityListItem>>()
        .RequireAuthorization(AuthExtensions.Policies.CuratorOrStudent);
    }
}
