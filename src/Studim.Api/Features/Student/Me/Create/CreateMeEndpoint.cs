using Microsoft.AspNetCore.Mvc;
using Studim.Api.Common.Result;
using Studim.Api.Features.Auth;

namespace Studim.Api.Features.Student.Me.Create;

public static class CreateMeEndpoint
{
    public static void MapCreateMeEndpoint(this IEndpointRouteBuilder app)
    {
        app.MapPost("/me", async (
            [FromBody] StudentCreateRequest request, 
            [FromServices] ICreateMeHandler handler,
            HttpContext httpContext,
            CancellationToken ct) =>
        {
            var result = await handler.HandleAsync(httpContext.User, request, ct);
            return result.ToApiResult(
                createdUri: result.IsSuccess ? $"/students/{result.Value.Id}" : null);
        })
        .WithTags("Me")
        .Produces<StudentResponse>(StatusCodes.Status201Created)
        .Produces<ProblemResponse>(StatusCodes.Status400BadRequest)
        .Produces<ProblemResponse>(StatusCodes.Status404NotFound)
        .RequireAuthorization(AuthExtensions.Policies.StudentOnly);
    }
}
