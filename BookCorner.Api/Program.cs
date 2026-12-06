using System.Runtime.InteropServices.ComTypes;
using BookCorner.Api.Data;
using BookCorner.Api.Filters;
using BookCorner.Api.Models;
using BookCorner.Api.Services;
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

builder.Services.AddScoped<IIdempotencyService, IdempotencyService>();
builder.Services.AddScoped<IdempotencyFilter>();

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
                new AuthorEntity { Name = "Author 3" },
                new AuthorEntity { Name = "Author 4" },
                new AuthorEntity { Name = "Author 5" },
                new AuthorEntity { Name = "Author 6" },
                new AuthorEntity { Name = "Author 7" },
                new AuthorEntity { Name = "Author 8" },
            });

            await context.SaveChangesAsync(cancellationToken);
        }
        if (!context.Set<BookEntity>().Any())
        {
            var author1 = context.Set<AuthorEntity>().FirstOrDefault(a => a.Name == "Author 1");
            var author2 = context.Set<AuthorEntity>().FirstOrDefault(a => a.Name == "Author 2");
            var author3 = context.Set<AuthorEntity>().FirstOrDefault(a => a.Name == "Author 3");
            var author4 = context.Set<AuthorEntity>().FirstOrDefault(a => a.Name == "Author 4");
            var author5 = context.Set<AuthorEntity>().FirstOrDefault(a => a.Name == "Author 5");
            var author6 = context.Set<AuthorEntity>().FirstOrDefault(a => a.Name == "Author 6");
            var author7 = context.Set<AuthorEntity>().FirstOrDefault(a => a.Name == "Author 7");
            var author8 = context.Set<AuthorEntity>().FirstOrDefault(a => a.Name == "Author 8");

            context.Set<BookEntity>().AddRange(new List<BookEntity>
            {
                new BookEntity { Title = "Complete AspNet Core", Description = "Description 1", AuthorId = author1!.Id, Price = 10 },
                new BookEntity { Title = "AspNet Core fundamentals", Description = "Description 2", AuthorId = author2!.Id, Price = 15 },
                new BookEntity { Title = "Dotnet core", Description = "Description 3", AuthorId = author3!.Id, Price = 15 },
                new BookEntity { Title = "Book 4", Description = "Description 4", AuthorId = author4!.Id, Price = 15 },
                new BookEntity { Title = "Book 5", Description = "Description 5", AuthorId = author5!.Id, Price = 15 },
                new BookEntity { Title = "Book 6", Description = "Description 6", AuthorId = author6!.Id, Price = 15 },
                new BookEntity { Title = "Book 7", Description = "Description 7", AuthorId = author7!.Id, Price = 15 },
                new BookEntity { Title = "Book 8", Description = "Description 8", AuthorId = author8!.Id, Price = 15 },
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

app.MapGet("/api/v1/books", async ([FromQuery] string? title,
    [FromQuery] string? author,
    [FromQuery] int? pageNumber,
    AppDbContext context) =>
{
    pageNumber = pageNumber ?? 1;
    const int pageSize = 2;

    var books = await context.Books
        .Include(b => b.Author)
        .Where(b => (string.IsNullOrEmpty(title) || b.Title.Contains(title)) &&
                    (string.IsNullOrEmpty(author) ||
                     b.Author.Name.Contains(author)))
        .OrderBy(b => b.Id)
        .Skip((int)((pageNumber - 1) * pageSize)!).Take(pageSize)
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

app.MapPost("/api/v1/books", async (
    [FromBody] CreateBookRequest request,
    AppDbContext context) =>
{
    var book = new BookEntity
    {
        Title = request.Title,
        Description = request.Description,
        Price = request.Price,
        Author = new AuthorEntity
        {
            Name = request.Author.Name
        }
    };

    context.Books.Add(book);
    await context.SaveChangesAsync();

    return Results.Created($"/api/v1/books/{book.Id}", book);
}).AddEndpointFilter<IdempotencyFilter>();

// bulk insert
app.MapPost("/api/v1/books/bulk", async (
    [FromBody] List<CreateBookRequest> requests,
    AppDbContext context, ILogger<Program> logger) =>
{
    var books = requests.Select(request => new BookEntity
    {
        Title = request.Title,
        Description = request.Description,
        Price = request.Price,
        Author = new AuthorEntity
        {
            Name = request.Author.Name
        }
    }).ToList();

    context.Books.AddRange(books);
    await context.SaveChangesAsync();

    return Results.Created($"/api/v1/books/bulk", books);
});

app.MapPut("/api/v1/books/{id:int}", async ([FromRoute]int id,
    [FromBody] UpdateBookRequest request,
    AppDbContext context) =>
{
    var book = await context.Books
        .Include(b => b.Author)
        .FirstOrDefaultAsync(b => b.Id == id);

    if (book == null)
    {
        return Results.NotFound();
    }

    book.Title = request.Title;
    book.Description = request.Description;
    book.Price = request.Price;
    //book.AuthorId = request.AuthorId;
    book.Author.Name = request.Author.Name;

    await context.SaveChangesAsync();

    return Results.NoContent();
});

// update records in bulk
app.MapPut("/api/v1/books/bulk", async ([FromBody] List<UpdateBookRequest> requests,
    AppDbContext context) =>
{
    var bookIds = requests.Select(r => r.Id).ToList();
    var books = await context.Books
        .Include(b => b.Author)
        .Where(b => bookIds.Contains(b.Id))
        .ExecuteUpdateAsync(x=>
            x.SetProperty(b => b.Title, b =>requests.First(r => r.Id == b.Id).Title)
            .SetProperty(b => b.Description, b => requests.First(r => r.Id == b.Id).Description)
            .SetProperty(b => b.Price, b => requests.First(r => r.Id == b.Id).Price)
            .SetProperty(b => b.Author.Name, b => requests.First(r => r.Id == b.Id).Author.Name));

    return Results.NoContent();
});

app.MapDelete("/api/v1/books/{id:int}", async ([FromRoute]int id, AppDbContext context) =>
{
    var book = await context.Books.FindAsync(id);

    if (book == null)
    {
        return Results.NotFound();
    }

    context.Books.Remove(book);
    await context.SaveChangesAsync();

    return Results.NoContent();
});

app.MapDelete("/api/v1/books/bulk", async ([FromBody] List<int> ids, AppDbContext context) =>
{
    var books = await context.Books.
        Where(b => ids.Contains(b.Id))
        .ExecuteDeleteAsync();

    return Results.NoContent();
});

app.UseHttpsRedirection();

app.Run();
