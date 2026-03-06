namespace SOLID.Fundamentals.Refactored.Orders;

public class ConsoleReceiptGenerator : IReceiptGenerator
{
    public void Generate(Order order)
    {
        Console.WriteLine($"Receipt generated for order {order.Id}");
    }
}
