using Microsoft.AspNetCore.Mvc;
using Studim.Api.Common.Result;
using Studim.Api.Features.Contact;
using Studim.Api.Features.Auth;

namespace Studim.Api.Features.Student.Contact.Update;

public static class UpdateContactEndpoint
{
    public static void MapUpdateContactEndpoint(this IEndpointRouteBuilder app)
    {
        app.MapPut("/{studentId:long}/contacts/{contactId:long}", async (
            [FromRoute] long studentId,
            [FromRoute] long contactId,
            [FromBody] ContactUpdateRequest request,
            [FromServices] IUpdateContactHandler handler,
            CancellationToken ct) =>
        {
            var result = await handler.HandleAsync(studentId, contactId, request, ct);
            return result.ToApiResult();
        })
        .WithTags("Students")
        .Produces<ContactResponse>()
        .Produces<ProblemResponse>(StatusCodes.Status400BadRequest)
        .Produces<ProblemResponse>(StatusCodes.Status404NotFound)
        .RequireAuthorization(AuthExtensions.Policies.CuratorOnly);
    }
}
