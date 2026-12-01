using Serilog;
var builder = WebApplication.CreateBuilder(args);

Log.Logger = new LoggerConfiguration()
    .WriteTo.Console()
    .CreateBootstrapLogger();

// Add services to the container.
// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
builder.Services.AddOpenApi();
builder.Services.AddSerilog(options =>
{
    options.ReadFrom.Configuration(builder.Configuration);
});

var app = builder.Build();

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

app.MapGet("/", (ILogger<Program> logger) =>
{
    logger.LogInformation("Default route accessed");
    return "Welcome to Book Corner API!";
}).WithTags("Default route");

app.MapGet("/api/hello", IResult (ILogger<Program> logger) =>
{
    logger.LogInformation("Handling /api/hello request");

    // var data = dbcontext.Books.ToList(); // Example of fetching data from the database
    // data is null
    // logger.LogError("Data fetched from the database is null");

    logger.LogError("An error occurred while handling /api/hello request");

    return Results.Ok("Hello Book Corner!");
}).WithTags("Hello route");

app.UseHttpsRedirection();

app.Run();
