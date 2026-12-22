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
builder.Services.AddHttpContextAccessor();
builder.Services.AddSingleton<ICachingService, CachingService2>();
builder.Services.AddSingleton<ICachingService, CachingService>();
builder.Services.AddSingleton<ICachingService, CachingService3>();
builder.Services.AddScoped<IUserService, UserService>();
builder.Services.AddTransient<IPaymentService, PaymentService>();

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
    options.UseInMemoryDatabase("BookCornerDb").UseAsyncSeeding(DatabaseSeeder.SeedAsync);
});

var app = builder.Build();

app.UseExceptionHandler();
app.UseStatusCodePages(async context =>
{
    var response = context.HttpContext.Response;
    response.ContentType = "application/json";
    var errorResponse = new
    {
        StatusCode = response.StatusCode,
        Message = response.StatusCode switch
        {
            400 => "Bad Request",
            401 => "Unauthorized",
            403 => "Forbidden",
            404 => "This record Not Found",
            500 => "Internal Server Error",
            _ => "An error occurred"
        }
    };

    await response.WriteAsJsonAsync(errorResponse);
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

app.MapGet("learning-di", (
    [FromServices]IEnumerable<ICachingService> cachingServices,
    [FromServices]IUserService userService,
    [FromServices]IUserService userService2,
    [FromServices]IPaymentService paymentService,
    [FromServices]IPaymentService paymentService2) =>
{
    var appGuids = cachingServices.Select(cs => cs.GetAppGuid());
    var userId = userService.GetUserId();
    var userId2 = userService2.GetUserId();
    var paymentResult = paymentService.GetAppGuid();
    var paymentResult2 = paymentService2.GetAppGuid();
    return Results.Ok(new
    {
        AppGuid = appGuids,
        UserId = userId,
        UserId2 = userId2,
        PaymentResult = paymentResult,
        PaymentResult2 = paymentResult2
    });
});

app.UseHttpsRedirection();

app.Run();
