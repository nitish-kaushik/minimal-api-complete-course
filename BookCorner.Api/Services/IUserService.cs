namespace BookCorner.Api.Services;

public interface IUserService
{
    string GetUserId();
}


public class UserService(
    IHttpContextAccessor httpContextAccessor,
    IServiceProvider serviceProvider) : IUserService
{
    public string GetUserId()
    {
        // Generate a unique identifier for the user (for demonstration purposes)
        // In a real application, you might retrieve this from authentication context or claims.
        // var paymentService = serviceProvider.GetRequiredService<IPaymentService>();
        // var id = paymentService.GetAppGuid();

        var emailService = ActivatorUtilities.GetServiceOrCreateInstance<EmailService>(serviceProvider);
       var emailResult = emailService.SendEmail();
        return httpContextAccessor.HttpContext?.TraceIdentifier + emailResult;// + "id from payment Service " + id;
    }
}
