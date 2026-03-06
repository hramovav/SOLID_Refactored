namespace SOLID.Fundamentals.Refactored.Discounts;

public class PremiumDiscountStrategy : IDiscountStrategy
{
    public string CustomerType => "Premium";
    public decimal Calculate(decimal orderAmount) => orderAmount * 0.10m;
}
