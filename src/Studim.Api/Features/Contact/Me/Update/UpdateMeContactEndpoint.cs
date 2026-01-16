using Microsoft.AspNetCore.Mvc;
using Studim.Api.Common.Result;
using Studim.Api.Features.Auth;

namespace Studim.Api.Features.Contact.Me.Update;

public static class UpdateMeContactEndpoint
{
    public static void MapUpdateMeContactEndpoint(this IEndpointRouteBuilder app)
    {
        app.MapPut("/me/{contactId:long}", async (
            [FromRoute] long contactId,
            [FromBody] ContactUpdateRequest request,
            [FromServices] IUpdateMeContactHandler handler,
            HttpContext httpContext,
            CancellationToken ct) =>
        {
            var result = await handler.HandleAsync(httpContext.User, contactId, request, ct);
            return result.ToApiResult();
        })
        .WithTags("Me")
        .Produces<ContactResponse>()
        .Produces<ProblemResponse>(StatusCodes.Status400BadRequest)
        .Produces<ProblemResponse>(StatusCodes.Status404NotFound)
        .RequireAuthorization(AuthExtensions.Policies.StudentOnly);
    }
}
