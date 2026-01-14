using Microsoft.AspNetCore.Mvc;
using Studim.Api.Common.Pagination;
using Studim.Api.Common.Result;
using Studim.Api.Features.Auth;

namespace Studim.Api.Features.Document.GetAll;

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
            var result = await handler.HandleAsync(pagination, filter, searchTerm, ct);
            return result.ToApiResult();
        })
        .WithTags("Document")
        .Produces<PaginatedResponse<DocumentDetailsListItem>>()
        .RequireAuthorization(AuthExtensions.Policies.CuratorOnly);
    }
}
