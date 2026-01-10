using Microsoft.AspNetCore.Mvc;
using Studim.Api.Common.Result;

namespace Studim.Api.Features.Enrollment.Me.Create;

public static class CreateMeEndpoint
{
    public static void MapCreateMeEnrollmentEndpoint(this IEndpointRouteBuilder app)
    {
        app.MapPost("/me", async (
            [FromBody] EnrollmentCreateRequest request,
            [FromServices] ICreateMeHandler handler,
            HttpContext httpContext,
            CancellationToken ct) =>
        {
            var result = await handler.HandleAsync(httpContext.User, request, ct);
            return result.ToApiResult();
        })
        .WithTags("Me")
        .Produces<EnrollmentResponse>()
        .Produces<ProblemResponse>(StatusCodes.Status400BadRequest)
        .RequireAuthorization(Auth.AuthExtensions.Policies.StudentOnly);
    }
}