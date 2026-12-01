
using EduHub.Application.Common;
using Microsoft.AspNetCore.Mvc;

namespace EduHubAPI.Common
{
    /// <summary>
    /// Provides extension methods for handling application results.
    /// </summary>
    public static class ResultExtensions
    {
        /// <summary>
        /// Converts an application result into an HTTP problem response.
        /// </summary>
        /// <param name="result">The application result to convert.</param>
        /// <returns>An HTTP response containing the problem details.</returns>
        public static IActionResult ToProblem(this Result result)
        {
            var status = result.Type switch
            {
                ErrorType.Validation => 400,
                ErrorType.Unauthorized => 401,
                ErrorType.Forbidden => 403,
                ErrorType.NotFound => 404,
                ErrorType.Conflict => 409,
                _ => 500
            };

            return new ObjectResult(
                new ProblemDetails
                {
                    Status = status,
                    Detail = result.Error
                })
            {
                StatusCode = status
            };
        }
    }
}
