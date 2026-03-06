namespace SOLID.Fundamentals.Refactored.Orders;

public class OrderValidator : IOrderValidator
{
    public void Validate(Order order)
    {
        if (order.TotalAmount <= 0)
        {
            throw new InvalidOperationException("Invalid order amount.");
        }
    }
}
