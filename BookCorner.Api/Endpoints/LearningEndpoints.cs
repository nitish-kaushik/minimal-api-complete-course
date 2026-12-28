using BookCorner.Api.Options;
using BookCorner.Api.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Options;

namespace BookCorner.Api.Endpoints;

public static class LearningEndpoints
{
    public static RouteGroupBuilder MapLearningEndpoints(this IEndpointRouteBuilder endpoints)
    {
        var learning = endpoints.MapGroup("/api/v1/learning")
            .WithTags("Learning")
            .WithDescription("Endpoints for learning purposes");

        learning.MapGet("di", async (
            [FromServices]IEnumerable<ICachingService> cachingServices,
            [FromServices]IUserService userService,
            [FromServices]IPaymentService paymentService,
            ILogger<Program> logger
            ) =>
        {
            await Task.Delay(3000); // Simulate some processing time
            logger.LogInformation("Received request for DI endpoint");
            var appGuids = cachingServices.Select(cs => cs.GetAppGuid());
            var userId = userService.GetUserId();
            var paymentResult = paymentService.GetAppGuid();
            logger.LogInformation("DI endpoint processed successfully");
            return Results.Ok(new
            {
                AppGuid = appGuids,
                UserId = userId,
                PaymentResult = paymentResult,
            });
        });

        learning.MapGet("configuration", (IConfiguration configuration) =>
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

        learning.MapGet("configuration-options", (
            IOptions<ListeningUrlsOptions> options,
            IOptionsSnapshot<ListeningUrlsOptions> optionsSnapshot,
            IOptionsMonitor<ListeningUrlsOptions> optionsMonitor) =>
        {
            var listeningUrls = options.Value;
            var listeningUrlsSnapshot = optionsSnapshot.Value;

            return Results.Ok(new
            {
                ListeningUrls = listeningUrls,
                ListeningUrlsSnapshot = listeningUrlsSnapshot
            });
        });

        return learning;
    }
}
