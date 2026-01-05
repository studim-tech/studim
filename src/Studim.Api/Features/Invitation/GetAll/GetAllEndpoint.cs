using Microsoft.AspNetCore.Mvc;
using Studim.Api.Common.Pagination;

namespace Studim.Api.Features.Invitation.GetAll;

public static class GetAllEndpoint
{
    public static void MapGetAllEndpoint(this IEndpointRouteBuilder app)
    {
        app.MapGet("/", async (
            [AsParameters] PaginationRequest pagination,
            [FromQuery] string? filter,
            [FromServices] IGetAllHandler handler,
            CancellationToken ct) =>
        {
            var result = await handler.HandleAsync(pagination, filter, ct);
            return Results.Ok(result.Value);
        })
        .WithTags("Invitations")
        .Produces<PaginatedResponse<GetAllInvitationsResponse>>();
    }
}
