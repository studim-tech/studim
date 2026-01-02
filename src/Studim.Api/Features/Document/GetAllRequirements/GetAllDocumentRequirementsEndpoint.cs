using Microsoft.AspNetCore.Mvc;
using Studim.Api.Common.Pagination;
using Studim.Api.Domain;

namespace Studim.Api.Features.Document.GetAllRequirements;

public static class GetAllDocumentRequirementsEndpoint
{
    public static void MapGetAllDocumentRequirementsEndpoints(this IEndpointRouteBuilder app)
    {
        app.MapGet("/requirements", async (
            [AsParameters] PaginationRequest request,
            [FromQuery] string? filter,
            [FromServices] IGetAllDocumentRequirementsHandler handler,
            CancellationToken ct) =>
        {
            var result = await handler.HandleAsync(request, filter, ct);
            return Results.Ok(result.Value);
        })
        .Produces<PaginatedResponse<GetAllDocumentRequirementsResponse>>();
    }
}
