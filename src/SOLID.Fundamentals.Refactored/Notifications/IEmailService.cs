namespace SOLID.Fundamentals.Refactored.Notifications;

public interface IEmailService
{
    void SendEmail(string to, string subject, string body);
}
