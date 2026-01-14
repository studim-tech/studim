using Microsoft.AspNetCore.Mvc;
using Studim.Api.Common.Pagination;
using Studim.Api.Common.Result;
using Studim.Api.Features.Auth;

namespace Studim.Api.Features.Student.GetAll;

public static class GetAllEndpoint
{
    public static void MapGetAllEndpoints(this IEndpointRouteBuilder app)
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
        .WithTags("Students")
        .Produces<PaginatedResponse<StudentListItem>>()
        .RequireAuthorization(AuthExtensions.Policies.CuratorOnly);
    }
}
