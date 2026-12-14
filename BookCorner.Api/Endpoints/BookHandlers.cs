using BookCorner.Api.Data;
using BookCorner.Api.Models;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.EntityFrameworkCore;

namespace BookCorner.Api.Endpoints;

public class BookHandlers(AppDbContext context, ILogger<BookHandlers> logger, LinkGenerator linkGenerator)
{
    public async Task<IResult> GetAllBooks(string? title,
        string? author,
        int? pageNumber
    )
    {
        {
            pageNumber = pageNumber ?? 1;
            const int pageSize = 5;

            var books = await context.Books
                .Include(b => b.Author)
                .Where(b => (string.IsNullOrEmpty(title) || b.Title.Contains(title)) &&
                            (string.IsNullOrEmpty(author) ||
                             b.Author.Name.Contains(author)))
                .OrderBy(b => b.Id)
                .Skip((int)((pageNumber - 1) * pageSize)!).Take(pageSize)
                .ToListAsync();

            var nextRoute = linkGenerator.GetPathByName("GetAllBooks", new { title, author, pageNumber = pageNumber + 1 });

            return Results.Ok(new {Books = books, NextPage = nextRoute});
        }
    }

    public async Task<Results<Ok<BookEntity>, NotFound>> GetBookById(int id)
    {
        var book = await context.Books
            .Include(b => b.Author)
            .FirstOrDefaultAsync(b => b.Id == id);

        if (book == null)
        {
            return TypedResults.NotFound();
        }

        return TypedResults.Ok(book);
    }

    public async Task<IResult> GetBookByName(string name)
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
    }

    public async Task<IResult> CreateBook(CreateBookRequest request)
    {
        var book = new BookEntity
        {
            Title = request.Title,
            Description = request.Description,
            Price = request.Price,
        };

        if (request.Author is not null)
        {
            book.Author = new AuthorEntity
            {
                Name = request.Author.Name
            };
        }

        context.Books.Add(book);
        await context.SaveChangesAsync();

        return Results.CreatedAtRoute("GetBookById", new { id = book.Id }, book);
    }

    public async Task<IResult> BulkInsertBooks(List<CreateBookRequest> requests)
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
    }

    public async Task<IResult> UpdateBook(int id, UpdateBookRequest request)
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
    }

    public async Task<IResult> BulkUpdateBooks(List<UpdateBookRequest> requests)
    {
        var bookIds = requests.Select(r => r.Id).ToList();
        var books = await context.Books
            .Include(b => b.Author)
            .Where(b => bookIds.Contains(b.Id))
            .ExecuteUpdateAsync(x =>
                x.SetProperty(b => b.Title, b => requests.First(r => r.Id == b.Id).Title)
                    .SetProperty(b => b.Description, b => requests.First(r => r.Id == b.Id).Description)
                    .SetProperty(b => b.Price, b => requests.First(r => r.Id == b.Id).Price)
                    .SetProperty(b => b.Author.Name, b => requests.First(r => r.Id == b.Id).Author.Name));

        return Results.NoContent();
    }

    public async Task<IResult> DeleteBook(int id)
    {
        var book = await context.Books.FindAsync(id);

        if (book == null)
        {
            return Results.NotFound();
        }

        context.Books.Remove(book);
        await context.SaveChangesAsync();

        return Results.NoContent();
    }

    public async Task<IResult> BulkDeleteBooks(List<int> ids)
    {
        await context.Books.Where(b => ids.Contains(b.Id))
            .ExecuteDeleteAsync();

        return Results.NoContent();
    }
}
