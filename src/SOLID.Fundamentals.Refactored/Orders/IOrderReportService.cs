namespace SOLID.Fundamentals.Refactored.Orders;

public interface IOrderReportService
{
    void GenerateMonthlyReport(IReadOnlyCollection<Order> orders);
}
