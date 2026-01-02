using Microsoft.AspNetCore.Mvc;
using Studim.Api.Common.Result;

namespace Studim.Api.Features.Document.UpdateRequirement;

public static class UpdateDocumentRequirementEndpoint
{
    public static void MapUpdateDocumentRequirementEndpoints(this IEndpointRouteBuilder app)
    {
        app.MapPut("/requirements/{requirementId:long}", async (
            [FromRoute] long requirementId,
            [FromBody] UpdateDocumentRequirementRequest request,
            [FromServices] IUpdateDocumentRequirementHandler handler,
            CancellationToken ct) =>
        {
            var result = await handler.HandleAsync(requirementId, request, ct);
            return result.ToApiResult();
        })
        .Produces<UpdateDocumentRequirementResponse>()
        .Produces<ProblemResponse>(StatusCodes.Status404NotFound);
    }
}
