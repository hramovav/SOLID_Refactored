namespace SOLID.Fundamentals.Refactored.Orders;

public class InMemoryOrderRepository : IOrderRepository
{
    private readonly List<Order> _orders = new();

    public void Add(Order order) => _orders.Add(order);

    public Order? GetById(int orderId) => _orders.FirstOrDefault(o => o.Id == orderId);

    public IReadOnlyCollection<Order> GetAll() => _orders.AsReadOnly();
}
