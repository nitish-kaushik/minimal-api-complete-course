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
        return  "From CachingService "+_appGuid;
    }
}

public class CachingService2 : ICachingService
{
    private readonly Guid _appGuid = Guid.NewGuid();

    public string GetAppGuid()
    {
        return  "From CachingService2 "+_appGuid;
    }
}

public class CachingService3 : ICachingService
{
    private readonly Guid _appGuid = Guid.NewGuid();

    public string GetAppGuid()
    {
        return  "From CachingService3 "+_appGuid;
    }
}
