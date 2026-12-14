using BookCorner.Api.Data;
using Microsoft.EntityFrameworkCore;

namespace BookCorner.Api.Services;

public interface IBookService
{
    Task<bool> IsUniqueTitleAsync(string title, CancellationToken cancellationToken = default);
}

public class BookService(AppDbContext dbContext) : IBookService
{
    public async Task<bool> IsUniqueTitleAsync(string title, CancellationToken cancellationToken = default)
    {
        return !await dbContext.Books.AnyAsync(b => b.Title == title, cancellationToken);
    }
}
