using BookCorner.Api.Exceptions;
using Microsoft.AspNetCore.Diagnostics;
using Microsoft.AspNetCore.Mvc;

namespace BookCorner.Api.Handlers;

public class ProductNotFoundExceptionHandler(ILogger<ProductNotFoundExceptionHandler> logger,
    IProblemDetailsService problemDetailsService) : IExceptionHandler
{
    public ValueTask<bool> TryHandleAsync(
        HttpContext httpContext,
        Exception exception,
        CancellationToken cancellationToken)
    {

        if (exception is not ProductNotFoundException)
        {
            return ValueTask.FromResult(false);
        }

        logger.LogError(exception, "An unhandled exception occurred while processing the request.");
        var problemDetailsContext = new ProblemDetailsContext
        {
            HttpContext = httpContext,
            Exception = exception,
            ProblemDetails = new ProblemDetails
            {
                Title = "Product not found.",
                Detail = exception.Message,
                Status = StatusCodes.Status404NotFound,
                Type = "https://example.com/errors/product-not-found"
            }
        };

        problemDetailsService.TryWriteAsync(problemDetailsContext);

        return ValueTask.FromResult(true);
    }
}
