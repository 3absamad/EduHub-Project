using EduHub.Application.Common;
using Microsoft.AspNetCore.Mvc;

namespace EduHubAPI.Common;

/// <summary>Extension methods for converting <see cref="Result"/> errors into HTTP ProblemDetails responses.</summary>
public static class ResultExtensions
{
    /// <summary>Converts a failed <see cref="Result"/> into an <see cref="IActionResult"/> with an RFC 7807 <see cref="ProblemDetails"/> payload.</summary>
    /// <param name="result">The failed operation result.</param>
    /// <returns>An HTTP problem response matching the error type.</returns>
    public static IActionResult ToProblem(this Result result)
    {
        var errorType = result.Type ?? ErrorType.Failure;
        var message = string.IsNullOrEmpty(result.Error) ? "An unexpected error occurred." : result.Error;

        var statusCode = errorType switch
        {
            ErrorType.Validation => StatusCodes.Status400BadRequest,
            ErrorType.Unauthorized => StatusCodes.Status401Unauthorized,
            ErrorType.Forbidden => StatusCodes.Status403Forbidden,
            ErrorType.NotFound => StatusCodes.Status404NotFound,
            ErrorType.Conflict => StatusCodes.Status409Conflict,
            ErrorType.Unprocessable => StatusCodes.Status422UnprocessableEntity,
            ErrorType.RateLimited => StatusCodes.Status429TooManyRequests,
            _ => StatusCodes.Status500InternalServerError
        };

        var problem = new ProblemDetails
        {
            Status = statusCode,
            Title = errorType.ToString(),
            Detail = message
        };

        return new ObjectResult(problem) { StatusCode = statusCode };
    }
}