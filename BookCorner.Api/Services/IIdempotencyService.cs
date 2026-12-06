using BookCorner.Api.Data;

namespace BookCorner.Api.Services;

public interface IIdempotencyService
{
    Task<IdempotencyEntity?> GetTheIdempotencyAsync(string key);
    Task MarkRequestAsProcessedAsync(string key,int statusCode);
}
