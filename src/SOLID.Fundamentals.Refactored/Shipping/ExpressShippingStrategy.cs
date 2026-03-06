namespace SOLID.Fundamentals.Refactored.Shipping;

public class ExpressShippingStrategy : IShippingCostStrategy
{
    public string ShippingMethod => "Express";
    public decimal Calculate(decimal weight, string destination) => 15.00m + (weight * 1.0m);
}
