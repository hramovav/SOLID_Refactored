namespace SOLID.Fundamentals.Refactored.Orders;

public interface INotificationSender
{
    void SendNotification(Order order);
}
