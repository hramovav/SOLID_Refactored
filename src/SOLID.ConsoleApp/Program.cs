using System;
using System.Text;
using SOLID.Fundamentals.Refactored;
using SOLID.Fundamentals.Refactored.Accounts;
using SOLID.Fundamentals.Refactored.Discounts;
using SOLID.Fundamentals.Refactored.Notifications;
using SOLID.Fundamentals.Refactored.Orders;
using SOLID.Fundamentals.Refactored.Shipping;

Console.OutputEncoding = Encoding.UTF8;

var regularOrder = new Order
{
    Id = 1,
    TotalAmount = 1500m,
    PaymentMethod = "Card",
    Items = new List<string> { "Keyboard", "Mouse" },
    CustomerEmail = "customer@example.com",
    CustomerPhone = "+70000000000"
};

IEmailService emailService = new EmailService();
ISmsService smsService = new SmsService();

var orderProcessor = new OrderProcessor(
    new InMemoryOrderRepository(),
    new OrderValidator(),
    new ConsolePaymentService(),
    new ConsoleInventoryService(),
    emailService,
    new ConsoleLogService(),
    new ConsoleReceiptGenerator(),
    new ConsoleOrderReportService(),
    new ConsoleOrderExportService());

orderProcessor.AddOrder(regularOrder);
orderProcessor.ProcessOrder(1);
orderProcessor.GenerateMonthlyReport();
orderProcessor.ExportToExcel("orders.xlsx");

var orderService = new OrderService(emailService, smsService);
orderService.PlaceOrder(regularOrder);

var notificationService = new NotificationService(emailService);
notificationService.SendPromotion(regularOrder.CustomerEmail, "20% discount for next purchase");

var discountCalculator = new DiscountCalculator(
    new IDiscountStrategy[]
    {
        new RegularDiscountStrategy(),
        new PremiumDiscountStrategy(),
        new VipDiscountStrategy(),
        new StudentDiscountStrategy(),
        new SeniorDiscountStrategy()
    },
    new IShippingCostStrategy[]
    {
        new StandardShippingStrategy(),
        new ExpressShippingStrategy(),
        new OvernightShippingStrategy(),
        new InternationalShippingStrategy()
    });

Console.WriteLine($"VIP discount: {discountCalculator.CalculateDiscount("VIP", 1000m)}");
Console.WriteLine($"International shipping: {discountCalculator.CalculateShippingCost("International", 2m, "Europe")}");

var bank = new Bank();
var checkingAccount = new CheckingAccount();
checkingAccount.Deposit(1000m);

var savingsAccount = new SavingsAccount();
savingsAccount.Deposit(1000m);

var fixedDeposit = new FixedDepositAccount(DateTime.Today.AddMonths(6));
fixedDeposit.Deposit(5000m);

bank.ProcessWithdrawal(checkingAccount, 200m);
bank.Transfer(checkingAccount, savingsAccount, 300m);
Console.WriteLine($"Fixed deposit interest: {fixedDeposit.CalculateInterest()}");
Console.WriteLine($"Fixed deposit can redeem today: {fixedDeposit.CanRedeem(DateTime.Today)}");

IOrderCrudOperations customerPortal = new CustomerPortal();
customerPortal.CreateOrder(regularOrder);
