using Microsoft.AspNetCore.Mvc;
using Studim.Api.Common.Result;

namespace Studim.Api.Features.Invitation.State.Update;

public static class UpdateStateEndpoint
{
    public static void MapUpdateStateEndpoint(this IEndpointRouteBuilder app)
    {
        app.MapPatch("/{id:long}/states", async (
            [FromRoute] long id,
            [FromBody] UpdateInvitationStateRequest request,
            [FromServices] IUpdateStateHandler handler,
            CancellationToken ct) =>
        {
            var result = await handler.HandleAsync(id, request, ct);
            return result.ToApiResult();
        })
        .WithTags("Invitations")
        .Produces<UpdateInvitationStateResponse>()
        .Produces<ProblemResponse>(StatusCodes.Status400BadRequest)
        .Produces<ProblemResponse>(StatusCodes.Status404NotFound);
    }
}