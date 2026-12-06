using BookCorner.Api.Services;

namespace BookCorner.Api.Filters;

public class IdempotencyFilter(IIdempotencyService idempotencyService) : IEndpointFilter
{
    public async ValueTask<object?> InvokeAsync(
        EndpointFilterInvocationContext context,
        EndpointFilterDelegate next)
    {
       // Get the key from request header

       var idempotencyKey = context.HttpContext.Request.Headers["App-Idempotency-Key"]
           .FirstOrDefault();

       // Check if the key is already processed

       if (!Guid.TryParse(idempotencyKey, out var parsedKey))
       {
           return Results.BadRequest("Invalid Idempotency Key");
       }

       // If yes, return the previous response

       var existing = await idempotencyService.GetTheIdempotencyAsync(parsedKey.ToString());
       if (existing != null)
       {
           context.HttpContext.Response.Headers["Idempotency-Replayed"] = "true";

           return Results.Content(
               "The request has already been processed.",
               "application/json",
               statusCode: existing.StatusCode);
       }

       // If no, continue to the next filter or endpoint
       var result = await next(context);
       if (result is IValueHttpResult valueResult)
       {
           var statusCode = ((result as IStatusCodeHttpResult)!).StatusCode
                            ?? StatusCodes.Status200OK;
            await idempotencyService.MarkRequestAsProcessedAsync
             (parsedKey.ToString(), statusCode);
       }

       return result;
    }
}
