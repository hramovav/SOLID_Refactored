namespace SOLID.Fundamentals.Refactored.Shipping;

public interface IShippingCostStrategy
{
    string ShippingMethod { get; }
    decimal Calculate(decimal weight, string destination);
}
