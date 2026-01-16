using Microsoft.AspNetCore.Mvc;
using Studim.Api.Common.Result;
using Studim.Api.Features.Contact;
using Studim.Api.Features.Auth;

namespace Studim.Api.Features.Student.Contact.Create;

public static class CreateContactEndpoint
{
    public static void MapCreateContactEndpoint(this IEndpointRouteBuilder app)
    {
        app.MapPost("/{studentId:long}/contacts", async (
            [FromServices] ICreateContactHandler handler,
            [FromRoute] long studentId,
            [FromBody] ContactCreateRequest request,
            CancellationToken ct) =>
        {
            var result = await handler.HandleAsync(studentId, request, ct);
            return result.ToApiResult(
                createdUri: result.IsSuccess ? $"/contacts/{result.Value.Id}" : null);
        })
        .WithTags("Students")
        .Produces<ContactResponse>(StatusCodes.Status201Created)
        .Produces<ProblemResponse>(StatusCodes.Status400BadRequest)
        .Produces<ProblemResponse>(StatusCodes.Status404NotFound)
        .RequireAuthorization(AuthExtensions.Policies.CuratorOnly);
    }
}
