namespace SOLID.Fundamentals.Refactored.Notifications;

public class OrderService
{
    private readonly IEmailService _emailService;
    private readonly ISmsService _smsService;

    public OrderService(IEmailService emailService, ISmsService smsService)
    {
        _emailService = emailService;
        _smsService = smsService;
    }

    public void PlaceOrder(Order order)
    {
        _emailService.SendEmail(order.CustomerEmail, "Order Confirmation", "Your order has been placed");
        _smsService.SendSms(order.CustomerPhone, "Your order has been placed");
    }
}
