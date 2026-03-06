namespace SOLID.Fundamentals.Refactored.Orders;

public interface IOrderCrudOperations
{
    void CreateOrder(Order order);
    void UpdateOrder(Order order);
    void DeleteOrder(int orderId);
}
