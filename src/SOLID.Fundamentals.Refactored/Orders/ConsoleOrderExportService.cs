namespace SOLID.Fundamentals.Refactored.Orders;

public class ConsoleOrderExportService : IOrderExportService
{
    public void Export(IReadOnlyCollection<Order> orders, string filePath)
    {
        Console.WriteLine($"Exporting {orders.Count} order(s) to {filePath}");
    }
}
