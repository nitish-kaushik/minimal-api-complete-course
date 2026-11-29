var builder = WebApplication.CreateBuilder(args);


builder.Logging.ClearProviders();
builder.Logging.AddSimpleConsole(options =>
{
    options.SingleLine = true;
    options.TimestampFormat = "yyyy-MM-dd HH:mm:ss ";
    //options.IncludeScopes = true;
   // options.UseUtcTimestamp = true;
});

// Add services to the container.
// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
builder.Services.AddOpenApi();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

app.MapGet("/", (ILogger<Program> logger) =>
{
    logger.LogInformation("Default route accessed");
    return "Welcome to Book Corner API!";
});

app.MapGet("/api/hello", (ILogger<Program> logger) =>
{
    logger.LogInformation("Handling /api/hello request");

    // var data = dbcontext.Books.ToList(); // Example of fetching data from the database
    // data is null
    // logger.LogError("Data fetched from the database is null");

    logger.LogError("An error occurred while handling /api/hello request");

    return "Hello Book Corner!";
});

app.UseHttpsRedirection();

app.Run();
