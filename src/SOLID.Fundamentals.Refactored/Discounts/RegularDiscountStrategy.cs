namespace SOLID.Fundamentals.Refactored.Discounts;

public class RegularDiscountStrategy : IDiscountStrategy
{
    public string CustomerType => "Regular";
    public decimal Calculate(decimal orderAmount) => orderAmount * 0.05m;
}
