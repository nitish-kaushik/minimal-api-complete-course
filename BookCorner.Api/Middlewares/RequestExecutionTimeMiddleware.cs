using System.Diagnostics;

namespace BookCorner.Api.Middlewares;

public class RequestExecutionTimeMiddleware(
    RequestDelegate next,
    ILogger<RequestExecutionTimeMiddleware> logger)
{
    public async Task InvokeAsync(HttpContext context)
    {
        logger.LogInformation("TimeMiddleware Request {Method} {Path} started", context.Request.Method, context.Request.Path);
        var stopwatch = Stopwatch.StartNew();
        await next(context);
        stopwatch.Stop();

        var executionTime = stopwatch.ElapsedMilliseconds;
        logger.LogInformation("TimeMiddleware Request {Method} {Path} executed in {ExecutionTime} ms",
            context.Request.Method, context.Request.Path, executionTime);
    }
}
