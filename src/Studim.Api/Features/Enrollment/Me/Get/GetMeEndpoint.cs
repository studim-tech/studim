using Microsoft.AspNetCore.Mvc;
using Studim.Api.Common.Result;
using Studim.Api.Features.Auth;

namespace Studim.Api.Features.Enrollment.Me.Get;

public static class GetMeEndpoint
{
    public static void MapGetMeEnrollmentEndpoint(this IEndpointRouteBuilder app)
    {
        app.MapGet("/me", async (
            [FromServices] IGetMeHandler handler,
            HttpContext httpContext,
            CancellationToken ct) =>
        {
            var result = await handler.HandleAsync(httpContext.User, ct);
            return result.ToApiResult();
        })
        .WithTags("Me")
        .Produces<IEnumerable<EnrollmentDetailResponse>>()
        .Produces<ProblemResponse>(StatusCodes.Status404NotFound)
        .RequireAuthorization(AuthExtensions.Policies.StudentOnly);
    }
}
