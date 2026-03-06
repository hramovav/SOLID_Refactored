namespace SOLID.Fundamentals.Refactored.Shipping;

public class StandardShippingStrategy : IShippingCostStrategy
{
    public string ShippingMethod => "Standard";
    public decimal Calculate(decimal weight, string destination) => 5.00m + (weight * 0.5m);
}
