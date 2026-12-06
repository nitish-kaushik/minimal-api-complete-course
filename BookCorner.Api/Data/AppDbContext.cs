using Microsoft.EntityFrameworkCore;

namespace BookCorner.Api.Data;

public class AppDbContext(DbContextOptions<AppDbContext> options) : DbContext(options)
{
    public DbSet<BookEntity> Books { get; set; } = null!;
    public DbSet<AuthorEntity> Authors { get; set; } = null!;
    public DbSet<IdempotencyEntity> IdempotencyEntities { get; set; } = null!;
}
