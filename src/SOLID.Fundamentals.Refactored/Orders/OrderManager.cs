namespace SOLID.Fundamentals.Refactored.Orders;

public class OrderManager : IOrderCrudOperations, IPaymentProcessor, IShipmentService, IInvoiceGenerator, INotificationSender, IReportingService, IExcelExporter, IDatabaseMaintenance
{
    public void CreateOrder(Order order) => Console.WriteLine("Order created");
    public void UpdateOrder(Order order) => Console.WriteLine("Order updated");
    public void DeleteOrder(int orderId) => Console.WriteLine("Order deleted");
    public void ProcessPayment(Order order) => Console.WriteLine("Payment processed");
    public void ShipOrder(Order order) => Console.WriteLine("Order shipped");
    public void GenerateInvoice(Order order) => Console.WriteLine("Invoice generated");
    public void SendNotification(Order order) => Console.WriteLine("Notification sent");
    public void GenerateReport(DateTime from, DateTime to) => Console.WriteLine("Report generated");
    public void ExportToExcel(string filePath) => Console.WriteLine("Exported to Excel");
    public void BackupDatabase() => Console.WriteLine("Database backed up");
    public void RestoreDatabase() => Console.WriteLine("Database restored");
}
