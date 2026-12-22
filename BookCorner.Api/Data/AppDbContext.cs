using Microsoft.EntityFrameworkCore;

namespace BookCorner.Api.Data;

public class AppDbContext(DbContextOptions<AppDbContext> options) : DbContext(options)
{
    public DbSet<BookEntity> Books { get; set; } = null!;
    public DbSet<AuthorEntity> Authors { get; set; } = null!;
    public DbSet<IdempotencyEntity> IdempotencyEntities { get; set; } = null!;
}



public static class DatabaseSeeder
{
    public static async Task SeedAsync(DbContext context, bool _, CancellationToken cancellationToken)
    {
        if (await context.Set<BookEntity>().AnyAsync(cancellationToken))
            return;

        var authors = Enumerable.Range(1, 8)
            .Select(i => new AuthorEntity { Name = $"Author {i}" })
            .ToList();

        context.Set<AuthorEntity>().AddRange(authors);

        context.Set<BookEntity>().AddRange(
            new BookEntity { Title = "Complete AspNet Core", Description = "Description 1" },
            new BookEntity { Title = "AspNet Core fundamentals", Description = "Description 2", Author = authors[1], Price = 15 },
            new BookEntity { Title = "Dotnet core", Description = "Description 3", Author = authors[2], Price = 15 },
            new BookEntity { Title = "Book 4", Description = "Description 4", Author = authors[3], Price = 15 },
            new BookEntity { Title = "Book 5", Description = "Description 5", Author = authors[4], Price = 15 },
            new BookEntity { Title = "Book 6", Description = "Description 6", Author = authors[5], Price = 15 },
            new BookEntity { Title = "Book 7", Description = "Description 7", Author = authors[6], Price = 15 },
            new BookEntity { Title = "Book 8", Description = "Description 8", Author = authors[7], Price = 15 });

        await context.SaveChangesAsync(cancellationToken);
    }
}
