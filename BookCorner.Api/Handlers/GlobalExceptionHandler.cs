using Microsoft.AspNetCore.Diagnostics;
using Microsoft.AspNetCore.Mvc;

namespace BookCorner.Api.Handlers;

public class GlobalExceptionHandler(ILogger<GlobalExceptionHandler> logger,
    IProblemDetailsService problemDetailsService) : IExceptionHandler
{
    public ValueTask<bool> TryHandleAsync(
        HttpContext httpContext,
        Exception exception,
        CancellationToken cancellationToken)
    {
        logger.LogError(exception, "An unhandled exception occurred while processing the request.");

        var problemDetailsContext = new ProblemDetailsContext
        {
            HttpContext = httpContext,
            Exception = exception,
            ProblemDetails = new ProblemDetails
            {
                Title = "An unexpected error occurred. Please try again later.",
                Detail = exception.Message,
                Status = StatusCodes.Status500InternalServerError,
                Type = "https://example.com/errors/unexpected-error"
            }
        };

        problemDetailsService.TryWriteAsync(problemDetailsContext);

        return ValueTask.FromResult(true);
    }
}
