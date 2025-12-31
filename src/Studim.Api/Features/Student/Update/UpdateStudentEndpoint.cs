using Studim.Api.Common;
using Studim.Api.Common.Result;

namespace Studim.Api.Features.Student.Update;

public static class UpdateStudentEndpoint
{
    public static void MapUpdateStudentEndpoint(this IEndpointRouteBuilder app)
    {
        app.MapPut("/{id:long}", async (
            long id,
            UpdateStudentRequest request,
            IUpdateStudentHandler handler,
            CancellationToken ct) =>
        {
            var result = await handler.HandleAsync(id, request, ct);
            return result.ToApiResult();
        })
        .WithName("UpdateStudent")
        .WithTags("Students")
        .Produces<UpdateStudentResponse>()
        .Produces<ProblemResponse>(StatusCodes.Status404NotFound);
    }
}
