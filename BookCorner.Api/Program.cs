using System.Runtime.InteropServices.ComTypes;
using System.Text.Json;
using BookCorner.Api.Data;
using BookCorner.Api.Endpoints;
using BookCorner.Api.Exceptions;
using BookCorner.Api.Filters;
using BookCorner.Api.Handlers;
using BookCorner.Api.Models;
using BookCorner.Api.Services;
using BookCorner.Api.Validators;
using FluentValidation;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Serilog;

var builder = WebApplication.CreateBuilder(args);

Log.Logger = new LoggerConfiguration()
    .WriteTo.Console()
    .CreateBootstrapLogger();

builder.Services.AddOpenApi();
builder.Services.AddSerilog(options => { options.ReadFrom.Configuration(builder.Configuration); });

builder.Services.AddScoped<IIdempotencyService, IdempotencyService>();
builder.Services.AddScoped<IBookService, BookService>();
builder.Services.AddScoped<IdempotencyFilter>();
builder.Services.AddScoped<BookHandlers>();
builder.Services.AddValidatorsFromAssemblyContaining<CreateBookValidator>();

builder.Services.AddExceptionHandler<ProductNotFoundExceptionHandler>();
builder.Services.AddExceptionHandler<GlobalExceptionHandler>();
//builder.Services.AddValidation();

builder.Services.AddProblemDetails(options =>
{
    options.CustomizeProblemDetails = context =>
    {
        context.ProblemDetails.Extensions["application"] = "BookCorner API";
        context.ProblemDetails.Extensions["dateTime"] = DateTime.UtcNow;
        context.ProblemDetails.Extensions["traceId"] = context.HttpContext.TraceIdentifier;
    };
});

builder.Services.ConfigureHttpJsonOptions(options =>
{
    options.SerializerOptions.PropertyNamingPolicy = JsonNamingPolicy.CamelCase;
    options.SerializerOptions.DefaultIgnoreCondition =
        System.Text.Json.Serialization.JsonIgnoreCondition.WhenWritingNull;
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
                new BookEntity
                {
                    Title = "Complete AspNet Core", Description = "Description 1"
                },
                new BookEntity
                {
                    Title = "AspNet Core fundamentals", Description = "Description 2", AuthorId = author2!.Id,
                    Price = 15
                },
                new BookEntity
                    { Title = "Dotnet core", Description = "Description 3", AuthorId = author3!.Id, Price = 15 },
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

app.UseExceptionHandler();

app.MapGet("dummy", () =>
{
    throw new Exception("Dummy exception");
});

app.MapGet("dummy-1", () =>
{
    throw new ProductNotFoundException("Not found exception");
});


app.MapGet("/products", async (IProblemDetailsService problemDetailsService, HttpContext httpContext) =>
{
    await problemDetailsService.WriteAsync(new ProblemDetailsContext
    {
        HttpContext = httpContext,
        ProblemDetails = new ProblemDetails
        {
            Title = "Products not found",
            Detail = "No products are available at the moment.",
            Status = StatusCodes.Status404NotFound,
            Type = "https://example.com/errors/products-not-found"
        }
    });
    //return Results.NotFound();
});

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

app.MapBookEndpoints();

app.UseHttpsRedirection();

app.Run();
