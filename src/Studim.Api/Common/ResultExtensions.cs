using FluentValidation.Results;

namespace Studim.Api.Common;

/// <summary>
/// Extension methods for Result pattern
/// </summary>
public static class ResultExtensions
{
    /// <summary>
    /// Converts a Result to an IResult for minimal API endpoints
    /// </summary>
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

    /// <summary>
    /// Converts a Result (without value) to an IResult
    /// </summary>
    public static IResult ToApiResult(this Result result)
    {
        if (result.IsSuccess)
            return Results.NoContent();

        return result.Error.Code switch
        {
            "NotFound" => Results.NotFound(new ProblemResponse(result.Error.Code, result.Error.Description)),
            "Conflict" => Results.Conflict(new ProblemResponse(result.Error.Code, result.Error.Description)),
            "Validation" => Results.BadRequest(new ProblemResponse(result.Error.Code, result.Error.Description)),
            "Forbidden" => Results.Forbid(),
            _ => Results.Problem(result.Error.Description)
        };
    }

    /// <summary>
    /// Creates a validation error from FluentValidation result
    /// </summary>
    public static Error ToError(this ValidationResult validationResult)
    {
        var errors = string.Join("; ", validationResult.Errors.Select(e => e.ErrorMessage));
        return Error.Validation(errors);
    }
}

/// <summary>
/// Standard problem response for API errors
/// </summary>
public sealed record ProblemResponse(string Code, string Message);
