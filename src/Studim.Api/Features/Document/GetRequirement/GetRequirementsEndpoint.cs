using Microsoft.AspNetCore.Mvc;
using Studim.Api.Common.Result;
using Studim.Api.Domain;

namespace Studim.Api.Features.Document.GetRequirement;

public static class GetRequirementsEndpoint
{
    public static void MapGetRequirementsEndpoints(this IEndpointRouteBuilder app)
    {
        app.MapGet("/requirements/{requirementId:long}", async (
            [FromRoute] long requirementId, 
            [FromServices] IGetRequirementsHandler handler, 
            CancellationToken ct) =>
        {
            var result = await handler.GetByIdAsync(requirementId, ct);
            return result.ToApiResult();
        })
        .Produces<GetDocumentRequirementResponse>()
        .Produces<ProblemResponse>(StatusCodes.Status404NotFound);
    }
}
