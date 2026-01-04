using Microsoft.AspNetCore.Mvc;
using Studim.Api.Common.Pagination;

namespace Studim.Api.Features.Invitation.GetAllInvitations;

public static class GetAllInvitationsEndpoint
{
    public static void MapGetAllInvitationsEndpoint(this IEndpointRouteBuilder app)
    {
        app.MapGet("/", async (
            [AsParameters] PaginationRequest pagination,
            [FromQuery] string? filter,
            [FromServices] IGetAllInvitationsHandler handler,
            CancellationToken ct) =>
        {
            var result = await handler.HandleAsync(pagination, filter, ct);
            return Results.Ok(result.Value);
        })
        .Produces<PaginatedResponse<GetAllInvitationsResponse>>();
    }
}
