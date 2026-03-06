namespace SOLID.Fundamentals.Refactored.Orders;

public interface IOrderExportService
{
    void Export(IReadOnlyCollection<Order> orders, string filePath);
}
