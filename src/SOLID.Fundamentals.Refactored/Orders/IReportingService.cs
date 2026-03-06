namespace SOLID.Fundamentals.Refactored.Orders;

public interface IReportingService
{
    void GenerateReport(DateTime from, DateTime to);
}
