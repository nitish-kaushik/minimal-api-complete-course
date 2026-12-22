namespace BookCorner.Api.Services;

public interface IEmailService
{
    string SendEmail();
}
public class EmailService : IEmailService
{
    public string SendEmail()
    {
        return "Email sent successfully!";
    }
}
