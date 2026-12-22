namespace BookCorner.Api.Services;

public interface ICachingService
{
    string GetAppGuid();
}

public class CachingService : ICachingService
{
    private readonly Guid _appGuid = Guid.NewGuid();

    public string GetAppGuid()
    {
        // var userService = serviceProvider.GetRequiredService<IUserService>();
        // var id= userService.GetUserId();
        return  " From CachingService " + _appGuid;
    }
}
