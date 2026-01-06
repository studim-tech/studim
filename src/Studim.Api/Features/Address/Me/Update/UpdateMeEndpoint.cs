using Microsoft.AspNetCore.Mvc;
using Studim.Api.Common.Result;
using Studim.Api.Features.Auth;

namespace Studim.Api.Features.Address.Me.Update;

public static class UpdateMeEndpoint
{
    public static void MapUpdateMeAddressEndpoint(this IEndpointRouteBuilder app)
    {
        app.MapPut("/me/{id:long}", async (
            [FromRoute] long id,
            [FromBody] UpdateMeAddressRequest request,
            [FromServices] IUpdateMeAddressHandler handler,
            HttpContext httpContext,
            CancellationToken ct) =>
        {
            var result = await handler.HandleAsync(httpContext.User, id, request, ct);
            return result.ToApiResult();
        })
        .WithTags("Me")
        .Produces<UpdateMeAddressResponse>()
        .Produces<ProblemResponse>(StatusCodes.Status400BadRequest)
        .Produces<ProblemResponse>(StatusCodes.Status404NotFound)
        .RequireAuthorization(AuthExtensions.Policies.StudentOnly);
    }
}
