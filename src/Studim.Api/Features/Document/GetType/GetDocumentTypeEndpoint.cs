using Microsoft.AspNetCore.Mvc;
using Studim.Api.Common.Result;

namespace Studim.Api.Features.Document.GetType;

public static class GetDocumentTypeEndpoint
{
    public static void MapGetDocumentTypeEndpoints(this IEndpointRouteBuilder app)
    {
        app.MapGet("/types/{typeId:long}", async (
            [FromRoute] long typeId,
            [FromServices] IGetDocumentTypeHandler handler,
            CancellationToken ct) =>
        {
            var result = await handler.HandleAsync(typeId, ct);
            return result.ToApiResult();
        })
        .Produces<GetDocumentTypeDetailResponse>()
        .Produces<ProblemResponse>(StatusCodes.Status404NotFound);
    }
}