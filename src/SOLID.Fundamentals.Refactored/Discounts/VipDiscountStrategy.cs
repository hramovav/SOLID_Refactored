namespace SOLID.Fundamentals.Refactored.Discounts;

public class VipDiscountStrategy : IDiscountStrategy
{
    public string CustomerType => "VIP";
    public decimal Calculate(decimal orderAmount) => orderAmount * 0.15m;
}
