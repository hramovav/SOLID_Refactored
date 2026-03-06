namespace SOLID.Fundamentals.Refactored.Orders;

public interface IPaymentService
{
    void Process(string paymentMethod, decimal amount);
}
