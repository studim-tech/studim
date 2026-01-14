using Microsoft.AspNetCore.Mvc;
using Studim.Api.Common.Pagination;
using Studim.Api.Features.Auth;

namespace Studim.Api.Features.Document.Type.GetAll;

public static class GetAllTypesEndpoint
{
    public static void MapGetAllTypesEndpoint(this IEndpointRouteBuilder app)
    {
        app.MapGet("/types", async (
            [AsParameters] PaginationRequest request,
            [FromQuery] string? filter,
            [FromQuery] string? searchTerm,
            [FromServices] IGetAllTypesHandler handler,
            CancellationToken ct) =>
        {
            var result = await handler.HandleAsync(request, filter, searchTerm, ct);
            return Results.Ok(result.Value);
        })
        .WithTags("Document")
        .Produces<PaginatedResponse<DocumentTypeListItem>>()
        .RequireAuthorization(AuthExtensions.Policies.CuratorOrStudent);
    }
}
