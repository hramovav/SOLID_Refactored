namespace SOLID.Fundamentals.Refactored.Orders;

public interface IPaymentProcessor
{
    void ProcessPayment(Order order);
}
