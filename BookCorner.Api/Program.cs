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
