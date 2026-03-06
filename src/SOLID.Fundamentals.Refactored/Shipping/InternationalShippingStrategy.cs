namespace SOLID.Fundamentals.Refactored.Shipping;

public class InternationalShippingStrategy : IShippingCostStrategy
{
    public string ShippingMethod => "International";

    public decimal Calculate(decimal weight, string destination) => destination switch
    {
        "USA" => 30.00m,
        "Europe" => 35.00m,
        "Asia" => 40.00m,
        _ => 50.00m
    };
}
