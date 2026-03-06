namespace SOLID.Fundamentals.Refactored.Notifications;

public interface ISmsService
{
    void SendSms(string phoneNumber, string message);
}
