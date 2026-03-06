namespace SOLID.Fundamentals.Refactored.Orders;

public class ConsolePaymentService : IPaymentService
{
    public void Process(string paymentMethod, decimal amount)
    {
        Console.WriteLine($"Payment of {amount:C} processed via {paymentMethod}");
    }
}
