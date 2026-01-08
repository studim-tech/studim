using Microsoft.AspNetCore.Mvc;
using Studim.Api.Common.Result;
using Studim.Api.Features.Auth;

namespace Studim.Api.Features.Document.Type.Update;

public static class UpdateTypeEndpoint
{
    public static void MapUpdateTypeEndpoint(this IEndpointRouteBuilder app)
    {
        app.MapPut("/types/{typeId:long}", async (
            [FromRoute] long typeId,
            [FromBody] DocumentTypeUpdateRequest request,
            [FromServices] IUpdateTypeHandler handler,
            CancellationToken ct) =>
        {
            var result = await handler.HandleAsync(typeId, request, ct);
            return result.ToApiResult();
        })
        .WithTags("Document")
        .Produces<DocumentTypeResponse>()
        .Produces<ProblemResponse>(StatusCodes.Status404NotFound)
        .RequireAuthorization(AuthExtensions.Policies.CuratorOnly);
    }
}
