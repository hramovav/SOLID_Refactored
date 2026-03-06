namespace SOLID.Fundamentals.Refactored.Orders;

public class ConsoleInventoryService : IInventoryService
{
    public void Update(List<string> items)
    {
        Console.WriteLine($"Inventory updated for {items.Count} item(s)");
    }
}
