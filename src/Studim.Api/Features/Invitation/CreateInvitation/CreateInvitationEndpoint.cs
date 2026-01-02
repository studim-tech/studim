using Microsoft.AspNetCore.Mvc;
using Studim.Api.Common.Result;

namespace Studim.Api.Features.Invitation.CreateInvitation;

public static class CreateInvitationEndpoint
{
    public static void MapCreateInvitationEndpoint(this IEndpointRouteBuilder app)
    {
        app.MapPost("/", async (
            [FromBody] CreateInvitationRequest request,
            [FromServices] ICreateInvitationHandler handler,
            CancellationToken ct) =>
        {
            var result = await handler.HandleAsync(request, ct);
            return result.ToApiResult(
                createdUri: result.IsSuccess ? $"/invitations/{result.Value.Token}" : null);
        })
        .Produces<CreateInvitationResponse>(StatusCodes.Status201Created)
        .Produces<ProblemResponse>(StatusCodes.Status400BadRequest)
        .Produces<ProblemResponse>(StatusCodes.Status409Conflict);
    } 
}