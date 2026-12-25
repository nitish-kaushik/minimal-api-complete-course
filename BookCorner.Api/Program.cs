using System.Runtime.InteropServices.ComTypes;
using System.Text.Json;
using BookCorner.Api.BackgroundServices;
using BookCorner.Api.Data;
using BookCorner.Api.Endpoints;
using BookCorner.Api.Exceptions;
using BookCorner.Api.Filters;
using BookCorner.Api.Handlers;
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

builder.Services.AddExceptionHandler<ProductNotFoundExceptionHandler>();
builder.Services.AddExceptionHandler<GlobalExceptionHandler>();
//builder.Services.AddValidation();

builder.Services.Configure<ListeningUrlsOptions>(builder.Configuration.GetSection("ListeningUrls"));
builder.Services.Configure<FeatureFlagsOptions>(builder.Configuration.GetSection("FeatureFlags"));

builder.Services.AddHostedService<GreetingBackGroundService>();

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

app.MapGet("learning-di", (
    [FromServices]IEnumerable<ICachingService> cachingServices,
    [FromServices]IUserService userService,
    [FromServices]IPaymentService paymentService) =>
{
    var appGuids = cachingServices.Select(cs => cs.GetAppGuid());
    var userId = userService.GetUserId();
    var paymentResult = paymentService.GetAppGuid();
    return Results.Ok(new
    {
        AppGuid = appGuids,
        UserId = userId,
        PaymentResult = paymentResult,
    });
});

app.MapGet("learning-configuration", (IConfiguration configuration) =>
{
    var appName = configuration["ApplicationName1"];
    var connectionString = configuration.GetConnectionString("InMemoryConnection");
    var defaultConnectionString = configuration.GetConnectionString("DefaultConnection");
    var url1 = configuration["ListeningUrls:Http"];
    var featureFlag = configuration.GetValue<bool>("FeatureFlags:Flag1");
    var dummyName1 = configuration["ListOfDummyData:1:Name"];

    return Results.Ok(new
    {
        ApplicationName = appName,
        ConnectionString = connectionString,
        DefaultConnectionString = defaultConnectionString,
        Url1 = url1,
        FeatureFlag = featureFlag,
        DummyName1 = dummyName1
    });
});

app.MapGet("learning-configuration-options", (
    IOptions<ListeningUrlsOptions> options,
    IOptionsSnapshot<ListeningUrlsOptions> optionsSnapshot) =>
{
    var listeningUrls = options.Value;
    var listeningUrlsSnapshot = optionsSnapshot.Value;

    return Results.Ok(new
    {
        ListeningUrls = listeningUrls,
        ListeningUrlsSnapshot = listeningUrlsSnapshot
    });
});


app.UseHttpsRedirection();

app.Run();
