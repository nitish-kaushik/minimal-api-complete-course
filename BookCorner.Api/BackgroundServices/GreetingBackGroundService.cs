using BookCorner.Api.Options;
using Microsoft.Extensions.Options;

namespace BookCorner.Api.BackgroundServices;

public class GreetingBackGroundService : BackgroundService
{
    private readonly ILogger<GreetingBackGroundService> logger;
    private readonly IOptionsMonitor<ListeningUrlsOptions> listeningUrlsOptions;

    public GreetingBackGroundService(ILogger<GreetingBackGroundService> logger,
        IOptionsMonitor<ListeningUrlsOptions> listeningUrlsOptions)
    {
        this.logger = logger;
        this.listeningUrlsOptions = listeningUrlsOptions;
        this.listeningUrlsOptions.OnChange(options =>
        {
            logger.LogInformation("Listening URLs changed: {HttpUrl}, {HttpsUrl}",
                options.Http,
                options.Https);
        });
    }

    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        while (!stoppingToken.IsCancellationRequested)
        {
            logger.LogInformation("Listening URLs: {HttpUrl}, {HttpsUrl}",
                listeningUrlsOptions.CurrentValue.Http,
                listeningUrlsOptions.CurrentValue.Https);
            await Task.Delay(10000, stoppingToken);
        }
    }
}
