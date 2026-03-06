namespace SOLID.Fundamentals.Refactored.Notifications;

public class NotificationService
{
    private readonly IEmailService _emailService;

    public NotificationService(IEmailService emailService)
    {
        _emailService = emailService;
    }

    public void SendPromotion(string email, string promotion)
    {
        _emailService.SendEmail(email, "Special Promotion", promotion);
    }
}
