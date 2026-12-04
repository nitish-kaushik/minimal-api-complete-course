using System.Runtime.InteropServices.ComTypes;
using BookCorner.Api.Data;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Serilog;

var builder = WebApplication.CreateBuilder(args);

Log.Logger = new LoggerConfiguration()
    .WriteTo.Console()
    .CreateBootstrapLogger();

builder.Services.AddOpenApi();
builder.Services.AddSerilog(options =>
{
    options.ReadFrom.Configuration(builder.Configuration);
});

builder.Services.AddDbContext<AppDbContext>(options =>
{
    options.UseInMemoryDatabase("BookCornerDb");
    options.UseAsyncSeeding(async (context, _, cancellationToken) =>
    {
        if (!context.Set<AuthorEntity>().Any())
        {
            context.Set<AuthorEntity>().AddRange(new List<AuthorEntity>
            {
                new AuthorEntity { Name = "Author 1" },
                new AuthorEntity { Name = "Author 2" },
            });

            await context.SaveChangesAsync(cancellationToken);
        }
        if (!context.Set<BookEntity>().Any())
        {
            var author1 = context.Set<AuthorEntity>().FirstOrDefault(a => a.Name == "Author 1");
            var author2 = context.Set<AuthorEntity>().FirstOrDefault(a => a.Name == "Author 2");

            context.Set<BookEntity>().AddRange(new List<BookEntity>
            {
                new BookEntity { Title = "Book 1", Description = "Description 1", AuthorId = author1!.Id, Price = 10 },
                new BookEntity { Title = "Book 2", Description = "Description 2", AuthorId = author2!.Id, Price = 15 },
            });

            await context.SaveChangesAsync(cancellationToken);
        }
    });
});

var app = builder.Build();

using (var scope = app.Services.CreateScope())
{
    var context = scope.ServiceProvider.GetRequiredService<AppDbContext>();
    await context.Database.EnsureCreatedAsync();
}

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
    app.UseSwaggerUI(ui =>
    {
        ui.SwaggerEndpoint("/openapi/v1.json", "Book Corner API v1");
        ui.RoutePrefix = "docs"; // Browse to /docs
        ui.DocumentTitle = "Book Corner API documentation";

        ui.DisplayRequestDuration();
        ui.EnableFilter();
        ui.EnableDeepLinking();
        ui.EnableTryItOutByDefault();
        ui.DocExpansion(
            Swashbuckle.AspNetCore.SwaggerUI.DocExpansion.List);
    });
}

app.MapGet("/api/v1/books", async (AppDbContext context) =>
{
    var books = await context.Books
        .Include(b => b.Author)
        .ToListAsync();

    return Results.Ok(books);
});

app.MapGet("/api/v1/books/{id:int}", async ([FromRoute]int id, AppDbContext context) =>
{
    var book = await context.Books
        .Include(b => b.Author)
        .FirstOrDefaultAsync(b => b.Id == id);

    if (book == null)
    {
        return Results.NotFound();
    }

    return Results.Ok(book);
});

app.MapGet("/api/v1/books/{name}", async (string name,
    AppDbContext context,
    ILogger<Program> logger) =>
{
    logger.LogInformation($"Searching for book with name '{name}'...");
    var book = await context.Books
        .Include(b => b.Author)
        .FirstOrDefaultAsync(b => b.Title == name);

    if (book == null)
    {
        logger.LogWarning($"Book with name '{name}' not found.");
        return Results.NotFound();
    }

    logger.LogInformation($"Book with name '{name}' found: {book.Title} by {book.Author.Name}");
    return Results.Ok(book);
});

app.UseHttpsRedirection();

app.Run();
