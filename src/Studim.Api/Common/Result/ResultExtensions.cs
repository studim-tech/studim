using FluentValidation.Results;

namespace Studim.Api.Common.Result;

/// <summary>
/// Represents a problem response for API errors.
/// </summary>
/// <param name="Code"></param>
/// <param name="Message"></param>
public sealed record ProblemResponse(string Code, string Message);

public static class ResultExtensions
{
    public static IResult ToApiResult<T>(this Result<T> result, string? createdUri = null)
    {
        return result.Match(
            onSuccess: value => createdUri is not null 
                ? Results.Created(createdUri, value) 
                : Results.Ok(value),
            onFailure: error => error.Code switch
            {
                "NotFound" => Results.NotFound(new ProblemResponse(error.Code, error.Description)),
                "Conflict" => Results.Conflict(new ProblemResponse(error.Code, error.Description)),
                "Validation" => Results.BadRequest(new ProblemResponse(error.Code, error.Description)),
                "Forbidden" => Results.Forbid(),
                _ => Results.Problem(error.Description)
            });
    }

    public static Error ToError(this ValidationResult validationResult)
    {
        var errors = string.Join("; ", validationResult.Errors.Select(e => e.ErrorMessage));
        return Error.Validation(errors);
    }
}

