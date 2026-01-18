using Microsoft.AspNetCore.Mvc;
using Studim.Api.Common.Result;
using Studim.Api.Features.Auth;

namespace Studim.Api.Features.Contact.Me.Create;

public static class CreateMeContactEndpoint
{
    public static void MapCreateMeContactEndpoint(this IEndpointRouteBuilder app)
    {
        app.MapPost("/me", async (
            [FromServices] ICreateMeContactHandler handler,
            [FromBody] ContactCreateRequest request,
            HttpContext httpContext,
            CancellationToken ct) =>
        {
            var result = await handler.HandleAsync(httpContext.User, request, ct);
            return result.ToApiResult(
                createdUri: result.IsSuccess ? $"/contacts/{result.Value.Id}" : null);
        })
        .WithTags("Me")
        .Produces<ContactResponse>(StatusCodes.Status201Created)
        .Produces<ProblemResponse>(StatusCodes.Status400BadRequest)
        .Produces<ProblemResponse>(StatusCodes.Status404NotFound)
        .RequireAuthorization(AuthExtensions.Policies.StudentOnly);
    }
}
