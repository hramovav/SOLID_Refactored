namespace SOLID.Fundamentals.Refactored.Orders;

public class ConsoleLogService : ILogService
{
    public void Write(string message)
    {
        Console.WriteLine($"LOG: {message}");
    }
}
