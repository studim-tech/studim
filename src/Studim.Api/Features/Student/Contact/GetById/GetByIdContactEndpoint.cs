using Microsoft.AspNetCore.Mvc;
using Studim.Api.Common.Result;
using Studim.Api.Features.Contact;
using Studim.Api.Features.Auth;

namespace Studim.Api.Features.Student.Contact.GetById;

public static class GetByIdContactEndpoint
{
    public static void MapGetByIdContactEndpoint(this IEndpointRouteBuilder app)
    {
        app.MapGet("/{studentId:long}/contacts/{contactId:long}", async (
            [FromRoute] long studentId,
            [FromRoute] long contactId,
            [FromServices] IGetByIdContactHandler handler,
            CancellationToken ct) =>
        {
            var result = await handler.HandleAsync(studentId, contactId, ct);
            return result.ToApiResult();
        })
        .WithTags("Students")
        .Produces<ContactDetailResponse>()
        .Produces<ProblemResponse>(StatusCodes.Status404NotFound)
        .RequireAuthorization(AuthExtensions.Policies.CuratorOnly);
    }
}
