using SOLID.Fundamentals.Refactored.Notifications;

namespace SOLID.Fundamentals.Refactored.Orders;

public class OrderProcessor
{
    private readonly IOrderRepository _orderRepository;
    private readonly IOrderValidator _orderValidator;
    private readonly IPaymentService _paymentService;
    private readonly IInventoryService _inventoryService;
    private readonly IEmailService _emailService;
    private readonly ILogService _logService;
    private readonly IReceiptGenerator _receiptGenerator;
    private readonly IOrderReportService _reportService;
    private readonly IOrderExportService _exportService;

    public OrderProcessor(
        IOrderRepository orderRepository,
        IOrderValidator orderValidator,
        IPaymentService paymentService,
        IInventoryService inventoryService,
        IEmailService emailService,
        ILogService logService,
        IReceiptGenerator receiptGenerator,
        IOrderReportService reportService,
        IOrderExportService exportService)
    {
        _orderRepository = orderRepository;
        _orderValidator = orderValidator;
        _paymentService = paymentService;
        _inventoryService = inventoryService;
        _emailService = emailService;
        _logService = logService;
        _receiptGenerator = receiptGenerator;
        _reportService = reportService;
        _exportService = exportService;
    }

    public void AddOrder(Order order)
    {
        _orderRepository.Add(order);
        Console.WriteLine($"Order {order.Id} added");
    }

    public void ProcessOrder(int orderId)
    {
        var order = _orderRepository.GetById(orderId);
        if (order is null)
        {
            Console.WriteLine($"Order {orderId} not found");
            return;
        }

        Console.WriteLine($"Processing order {orderId}");
        _orderValidator.Validate(order);
        _paymentService.Process(order.PaymentMethod, order.TotalAmount);
        _inventoryService.Update(order.Items);
        _emailService.SendEmail(order.CustomerEmail, "Order processed", $"Order {order.Id} processed");
        _logService.Write($"Order {order.Id} processed at {DateTime.Now}");
        _receiptGenerator.Generate(order);
    }

    public void GenerateMonthlyReport()
    {
        _reportService.GenerateMonthlyReport(_orderRepository.GetAll());
    }

    public void ExportToExcel(string filePath)
    {
        _exportService.Export(_orderRepository.GetAll(), filePath);
    }
}
