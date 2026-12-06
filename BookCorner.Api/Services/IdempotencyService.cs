using BookCorner.Api.Data;
using Microsoft.EntityFrameworkCore;

namespace BookCorner.Api.Services;

public class IdempotencyService(AppDbContext dbContext) : IIdempotencyService
{
    public async Task<IdempotencyEntity?> GetTheIdempotencyAsync(string key)
    {
        return await dbContext.IdempotencyEntities
            .FirstOrDefaultAsync(e => e.Key == key);
    }

    public async Task MarkRequestAsProcessedAsync(string key, int statusCode)
    {
        var entity = new IdempotencyEntity
        {
            Key = key,
            CreatedAt = DateTime.UtcNow,
            StatusCode = statusCode
        };

        dbContext.IdempotencyEntities.Add(entity);
        await dbContext.SaveChangesAsync();
    }
}
