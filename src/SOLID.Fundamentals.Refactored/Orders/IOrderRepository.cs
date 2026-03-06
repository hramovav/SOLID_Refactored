namespace SOLID.Fundamentals.Refactored.Orders;

public interface IOrderRepository
{
    void Add(Order order);
    Order? GetById(int orderId);
    IReadOnlyCollection<Order> GetAll();
}
