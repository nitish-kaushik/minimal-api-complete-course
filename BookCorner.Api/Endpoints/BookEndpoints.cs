using BookCorner.Api.Data;
using BookCorner.Api.Filters;
using BookCorner.Api.Models;
using FluentValidation;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Validation;

namespace BookCorner.Api.Endpoints;

public static class BookEndpoints
{
    public static RouteGroupBuilder MapBookEndpoints(this IEndpointRouteBuilder endpoints)
    {
        var books = endpoints.MapGroup("/api/v1/books")
            .WithTags("Books")
            .WithDescription("Operations related to books");

        books.MapGet("", async ([FromQuery] string? title,
                [FromQuery] string? author,
                [FromQuery] int? pageNumber, BookHandlers handlers) =>
            await handlers.GetAllBooks(title, author, pageNumber)
        ).WithName("GetAllBooks");

        books.MapGet("{id:int}", async ([FromRoute] int id, BookHandlers handlers) =>
            await handlers.GetBookById(id)
        ).WithName("GetBookById");
            // .Produces<BookEntity>(StatusCodes.Status200OK)
            // .Produces(StatusCodes.Status404NotFound);

        books.MapGet("{name}", async (string name, BookHandlers handlers) =>
            await handlers.GetBookByName(name)
        ).WithName("GetBookByName");

        books.MapPost("", async (
            [FromBody] CreateBookRequest request, BookHandlers handlers,
            IValidator<CreateBookRequest> validator) =>
        {
            var validationResult = await validator.ValidateAsync(request);
            if (!validationResult.IsValid)
            {
                return Results.ValidationProblem(validationResult.ToDictionary());
            }

            return await handlers.CreateBook(request);
        });
        //.AddEndpointFilter<IdempotencyFilter>();

        // bulk insert
        books.MapPost("bulk",
            async ([FromBody] List<CreateBookRequest> requests, BookHandlers handlers) =>
            await handlers.BulkInsertBooks(requests)
        );

        books.MapPut("{id:int}",
            async ([FromRoute] int id, [FromBody] UpdateBookRequest request, BookHandlers handlers) =>
            await handlers.UpdateBook(id, request)
        );

        // update records in bulk
        books.MapPut("bulk",
            async ([FromBody] List<UpdateBookRequest> requests, BookHandlers handlers) =>
            await handlers.BulkUpdateBooks(requests)
        );

        books.MapDelete("{id:int}", async ([FromRoute] int id, BookHandlers handlers) =>
            await handlers.DeleteBook(id)
        );

        books.MapDelete("bulk", async ([FromBody] List<int> ids, BookHandlers handlers) =>
            await handlers.BulkDeleteBooks(ids)
        );

        return books;
    }
}
