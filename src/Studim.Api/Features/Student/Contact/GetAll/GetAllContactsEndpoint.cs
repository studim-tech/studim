using Microsoft.AspNetCore.Mvc;
using Studim.Api.Common.Result;
using Studim.Api.Features.Contact;
using Studim.Api.Features.Auth;

namespace Studim.Api.Features.Student.Contact.GetAll;

public static class GetAllContactsEndpoint
{
    public static void MapGetAllContactsEndpoint(this IEndpointRouteBuilder app)
    {
        app.MapGet("/{studentId:long}/contacts", async (
            [FromRoute] long studentId,
            [FromServices] IGetAllContactsHandler handler,
            CancellationToken ct) =>
        {
            var result = await handler.HandleAsync(studentId, ct);
            return result.ToApiResult();
        })
        .WithTags("Students")
        .Produces<IEnumerable<ContactListItem>>()
        .Produces<ProblemResponse>(StatusCodes.Status404NotFound)
        .RequireAuthorization(AuthExtensions.Policies.CuratorOnly);
    }
}
