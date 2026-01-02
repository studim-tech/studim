using Microsoft.AspNetCore.Mvc;
using Studim.Api.Common.Result;

namespace Studim.Api.Features.Document.UpdateType;

public static class UpdateDocumentTypeEndpoint
{
    public static void MapUpdateDocumentTypeEndpoints(this IEndpointRouteBuilder app)
    {
        app.MapPut("/types/{typeId:long}", async (
            [FromRoute] long typeId,
            [FromBody] UpdateDocumentTypeRequest request,
            [FromServices] IUpdateDocumentTypeHandler handler,
            CancellationToken ct) =>
        {
            var result = await handler.HandleAsync(typeId, request, ct);
            return result.ToApiResult();
        })
        .Produces<UpdateDocumentTypeResponse>()
        .Produces<ProblemResponse>(StatusCodes.Status404NotFound);
    }
}
