using Microsoft.AspNetCore.Mvc;
using Studim.Api.Common.Pagination;
using Studim.Api.Features.Auth;

namespace Studim.Api.Features.DocumentType.GetAll;

public static class GetAllEndpoint
{
    public static void MapGetAllEndpoint(this IEndpointRouteBuilder app)
    {
        app.MapGet("/", async (
            [AsParameters] PaginationRequest request,
            [FromQuery] string? filter,
            [FromQuery] string? searchTerm,
            [FromServices] IGetAllHandler handler,
            CancellationToken ct) =>
        {
            var result = await handler.HandleAsync(request, filter, searchTerm, ct);
            return Results.Ok(result.Value);
        })
        .WithTags("DocumentTypes")
        .Produces<PaginatedResponse<DocumentTypeListItem>>()
        .RequireAuthorization(AuthExtensions.Policies.CuratorOrStudent);
    }
}
