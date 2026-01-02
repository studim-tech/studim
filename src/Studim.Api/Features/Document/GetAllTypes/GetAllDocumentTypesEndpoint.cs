using Microsoft.AspNetCore.Mvc;
using Studim.Api.Common.Pagination;

namespace Studim.Api.Features.Document.GetAllTypes;

public static class GetAllDocumentTypesEndpoint
{
    public static void MapGetAllDocumentTypesEndpoints(this IEndpointRouteBuilder app)
    {
        app.MapGet("/types", async (
            [AsParameters] PaginationRequest request,
            [FromQuery] string? filter,
            [FromServices] IGetAllDocumentTypesHandler handler,
            CancellationToken ct) =>
        {
            var result = await handler.HandleAsync(request, filter, ct);
            return Results.Ok(result.Value);
        })
        .Produces<PaginatedResponse<GetAllDocumentTypesResponse>>();
    }
}
