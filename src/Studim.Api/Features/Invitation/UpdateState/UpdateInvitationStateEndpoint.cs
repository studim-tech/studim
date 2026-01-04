using Microsoft.AspNetCore.Mvc;
using Studim.Api.Common.Result;

namespace Studim.Api.Features.Invitation.UpdateState;

public static class UpdateInvitationStateEndpoint
{
    public static void MapUpdateInvitationStateEndpoint(this IEndpointRouteBuilder app)
    {
        app.MapPatch("/{id:long}/states", async (
            [FromRoute] long id,
            [FromBody] UpdateInvitationStateRequest request,
            [FromServices] IUpdateInvitationStateHandler handler,
            CancellationToken ct) =>
        {
            var result = await handler.HandleAsync(id, request, ct);
            return result.ToApiResult();
        })
        .Produces<UpdateInvitationStateResponse>()
        .Produces<ProblemResponse>(StatusCodes.Status400BadRequest)
        .Produces<ProblemResponse>(StatusCodes.Status404NotFound);
    }
}