using Microsoft.AspNetCore.Mvc;
using Studim.Api.Common.Result;
using Studim.Api.Features.Auth;

namespace Studim.Api.Features.DocumentType.Update;

public static class UpdateEndpoint
{
    public static void MapUpdateEndpoint(this IEndpointRouteBuilder app)
    {
        app.MapPut("/{id:long}", async (
            [FromRoute] long id,
            [FromBody] DocumentTypeUpdateRequest request,
            [FromServices] IUpdateHandler handler,
            CancellationToken ct) =>
        {
            var result = await handler.HandleAsync(id, request, ct);
            return result.ToApiResult();
        })
        .WithTags("DocumentTypes")
        .Produces<DocumentTypeResponse>()
        .Produces<ProblemResponse>(StatusCodes.Status404NotFound)
        .RequireAuthorization(AuthExtensions.Policies.CuratorOnly);
    }
}
