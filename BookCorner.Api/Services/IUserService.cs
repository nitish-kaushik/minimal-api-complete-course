namespace BookCorner.Api.Services;

public interface IUserService
{
    string GetUserId();
}


public class UserService(IHttpContextAccessor httpContextAccessor) : IUserService
{
    public string GetUserId()
    {
        // Generate a unique identifier for the user (for demonstration purposes)
        // In a real application, you might retrieve this from authentication context or claims.
        return httpContextAccessor.HttpContext?.TraceIdentifier ?? Guid.NewGuid().ToString();
    }
}
