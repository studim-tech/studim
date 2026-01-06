using Microsoft.AspNetCore.Mvc;
using Studim.Api.Common.Result;
using Studim.Api.Features.Auth;

namespace Studim.Api.Features.Address.Me.GetAll;

public static class GetAllMeEndpoint
{
    public static void MapGetAllMeAddressesEndpoint(this IEndpointRouteBuilder app)
    {
        app.MapGet("/me", async (
            [FromServices] IGetAllMeAddressesHandler handler,
            HttpContext httpContext,
            CancellationToken ct) =>
        {
            var result = await handler.HandleAsync(httpContext.User, ct);
            return result.ToApiResult();
        })
        .WithTags("Me")
        .Produces<IEnumerable<GetAllMeAddressResponse>>()
        .Produces<ProblemResponse>(StatusCodes.Status404NotFound)
        .RequireAuthorization(AuthExtensions.Policies.StudentOnly);
    }
}
