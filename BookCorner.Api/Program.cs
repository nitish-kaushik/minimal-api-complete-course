using System.Runtime.InteropServices.ComTypes;
using System.Text.Json;
using BookCorner.Api.BackgroundServices;
using BookCorner.Api.Data;
using BookCorner.Api.Endpoints;
using BookCorner.Api.Exceptions;
using BookCorner.Api.Filters;
using BookCorner.Api.Handlers;
using BookCorner.Api.Middlewares;
using BookCorner.Api.Models;
using BookCorner.Api.Options;
using BookCorner.Api.Services;
using BookCorner.Api.Validators;
using FluentValidation;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;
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
builder.Services.AddSingleton<ICachingService, CachingService>();
builder.Services.AddScoped<IUserService, UserService>();
builder.Services.AddTransient<IPaymentService, PaymentService>();
builder.Services.AddTransient<EmailService>();
builder.Services.AddScoped<RequestExecutionTimeMiddleware2>();

builder.Services.AddExceptionHandler<ProductNotFoundExceptionHandler>();
builder.Services.AddExceptionHandler<GlobalExceptionHandler>();
//builder.Services.AddValidation();

builder.Services.Configure<ListeningUrlsOptions>(builder.Configuration.GetSection("ListeningUrls"));
builder.Services.Configure<FeatureFlagsOptions>(builder.Configuration.GetSection("FeatureFlags"));

//builder.Services.AddHostedService<GreetingBackGroundService>();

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
    options.UseInMemoryDatabase(builder.Configuration.GetConnectionString("InMemoryConnection")!)
        .UseAsyncSeeding(DatabaseSeeder.SeedAsync);
});

var app = builder.Build();

// app.UseMiddleware<RequestExecutionTimeMiddleware>();
// app.UseMiddleware<RequestExecutionTimeMiddleware2>();

// To track the request details
app.Use(async (context, next) =>
{
    Log.Information("Received request: {Method} {Path}", context.Request.Method, context.Request.Path);
    await next();
    Log.Information("Response status code: {StatusCode}", context.Response.StatusCode);
});

// app.Use(async (context, next) =>
// {
//     Log.Information("Middleware 2: Before next()");
//     await next();
//     Log.Information("Middleware 2: After next()");
// });

app.UseWhen(context => context.Request.Query["debug"] == "true",
    appBuilder =>
{
    appBuilder.Use(async (context, next) =>
    {
        Log.Information("Debug middleware: Before next()");
        await next();
        Log.Information("Debug middleware: After next()");
    });
});

// app.Use(async (context, next) =>
// {
//     Log.Information("Middleware 3: Before next()");
//     await next();
//     Log.Information("Middleware 3: After next()");
// });

app.Map("/api/v1/books",
    appBuilder =>
{
    appBuilder.Use(async (context, next) =>
    {
        Log.Information("Books middleware: Before next()");
        await next();
        Log.Information("Books middleware: After next()");
    });

    appBuilder.Run(async context =>
    {
        Log.Information("Books endpoint reached");
        context.Response.StatusCode = 503;
        await context.Response.WriteAsync("Books endpoint is under maintenance. Please try again later.");
    });
});

app.MapWhen(context => context.Request.Query["maintenance"] == "true",
    appBuilder =>
{
    appBuilder.Run(async context =>
    {
        Log.Information("Maintenance mode: Handling request");
        context.Response.StatusCode = 503;
        await context.Response.WriteAsync("App is under maintenance. Please try again later.");
    });
});

// app.Run(async (context) =>
// {
//     Log.Information("Final middleware: Handling request");
//     context.Response.StatusCode = 503;
//     await context.Response.WriteAsync("App is under maintenance. Please try again later.");
// });

app.UseExceptionHandler();
app.UseStatusCodePages();

using (var scope = app.Services.CreateScope())
{
    var context = scope.ServiceProvider.GetRequiredService<AppDbContext>();
    await context.Database.EnsureCreatedAsync();
}

// Configure the HTTP request pipeline.
// if (app.Environment.IsDevelopment())
// {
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
//}

app.MapBookEndpoints();
app.MapLearningEndpoints();

app.UseHttpsRedirection();

app.Run();
