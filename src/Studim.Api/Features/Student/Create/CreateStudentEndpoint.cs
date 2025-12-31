using Studim.Api.Common;
using Studim.Api.Common.Result;

namespace Studim.Api.Features.Student.Create;

public static class CreateStudentEndpoint
{
    public static void MapCreateStudentEndpoint(this IEndpointRouteBuilder app)
    {
        app.MapPost("/{invitationToken}", async (
            string invitationToken,
            CreateStudentRequest request, 
            ICreateStudentHandler handler, 
            CancellationToken ct) =>
        {
            var result = await handler.HandleAsync(invitationToken, request, ct);
            return result.ToApiResult(
                createdUri: result.IsSuccess ? $"/students/{result.Value.Id}" : null);
        })
        .WithName("CreateStudent")
        .WithTags("Students")
        .Produces<CreateStudentResponse>(StatusCodes.Status201Created)
        .Produces<ProblemResponse>(StatusCodes.Status400BadRequest)
        .Produces<ProblemResponse>(StatusCodes.Status404NotFound);
    }
}