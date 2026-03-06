namespace SOLID.Fundamentals.Refactored.Orders;

public class CustomerPortal : IOrderCrudOperations
{
    public void CreateOrder(Order order) => Console.WriteLine("Order created by customer");
    public void UpdateOrder(Order order) => Console.WriteLine("Order updated by customer");
    public void DeleteOrder(int orderId) => Console.WriteLine("Order deleted by customer");
}
