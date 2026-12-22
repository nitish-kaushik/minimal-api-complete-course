namespace BookCorner.Api.Services;

public interface ICachingService
{
    Guid GetAppGuid();
}

public class CachingService : ICachingService
{
    private readonly Guid _appGuid = Guid.NewGuid();

    public Guid GetAppGuid()
    {
        return _appGuid;
    }
}
