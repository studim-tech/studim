using Microsoft.AspNetCore.Mvc;
using Studim.Api.Common.Result;
using Studim.Api.Features.Auth;

namespace Studim.Api.Features.Document.Type.GetById;

public static class GetByIdTypeEndpoint
{
    public static void MapGetByIdTypeEndpoint(this IEndpointRouteBuilder app)
    {
        app.MapGet("/types/{typeId:long}", async (
            [FromRoute] long typeId,
            [FromServices] IGetByIdTypeHandler handler,
            CancellationToken ct) =>
        {
            var result = await handler.HandleAsync(typeId, ct);
            return result.ToApiResult();
        })
        .WithTags("Document")
        .Produces<DocumentTypeResponse>()
        .Produces<ProblemResponse>(StatusCodes.Status404NotFound)
        .RequireAuthorization(AuthExtensions.Policies.CuratorOrStudent);
    }
}