namespace BookCorner.Api.Services;


public interface IPaymentService
{
    Guid GetAppGuid();
}

public class PaymentService : IPaymentService
{
    private readonly Guid _appGuid = Guid.NewGuid();

    public Guid GetAppGuid()
    {
        return _appGuid;
    }
}
