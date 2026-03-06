namespace SOLID.Fundamentals.Refactored.Orders;

public class ConsoleOrderReportService : IOrderReportService
{
    public void GenerateMonthlyReport(IReadOnlyCollection<Order> orders)
    {
        var totalRevenue = orders.Sum(o => o.TotalAmount);
        Console.WriteLine($"Monthly Report: {orders.Count} orders, Revenue: {totalRevenue:C}");
    }
}
