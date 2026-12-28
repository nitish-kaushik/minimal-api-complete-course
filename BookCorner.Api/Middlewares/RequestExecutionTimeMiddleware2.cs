using System.Diagnostics;

namespace BookCorner.Api.Middlewares;

public class RequestExecutionTimeMiddleware2(
    ILogger<RequestExecutionTimeMiddleware2> logger) : IMiddleware
{
    public async Task InvokeAsync(HttpContext context, RequestDelegate next)
    {
        logger.LogInformation("TimeMiddleware2 Request {Method} {Path} started", context.Request.Method, context.Request.Path);

        var stopwatch = Stopwatch.StartNew();
        await next(context);
        stopwatch.Stop();

        var executionTime = stopwatch.ElapsedMilliseconds;
        logger.LogInformation("TimeMiddleware2 Request {Method} {Path} executed in {ExecutionTime} ms",
            context.Request.Method, context.Request.Path, executionTime);
    }
}
