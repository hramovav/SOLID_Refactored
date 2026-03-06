namespace SOLID.Fundamentals.Refactored.Shipping;

public class OvernightShippingStrategy : IShippingCostStrategy
{
    public string ShippingMethod => "Overnight";
    public decimal Calculate(decimal weight, string destination) => 25.00m + (weight * 2.0m);
}
