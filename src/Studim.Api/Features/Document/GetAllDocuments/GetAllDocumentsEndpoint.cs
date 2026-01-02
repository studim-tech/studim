using Microsoft.AspNetCore.Mvc;
using Studim.Api.Common.Pagination;

namespace Studim.Api.Features.Document.GetAllDocuments;

public static class GetAllDocumentsEndpoint
{
    public static void MapGetAllDocumentsEndpoints(this IEndpointRouteBuilder app)
    {
        app.MapGet("/", async (
            [AsParameters] PaginationRequest pagination,
            [FromQuery] string? filter,
            [FromServices] IGetAllDocumentsHandler handler,
            CancellationToken ct) =>
        {
            var result = await handler.HandleAsync(pagination, filter, ct);
            return Results.Ok(result.Value);
        })
        .Produces<PaginatedResponse<GetAllDocumentsResponse>>();
    }
}
